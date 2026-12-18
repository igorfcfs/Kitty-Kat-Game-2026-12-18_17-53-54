using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Monta as animações (Idle, Walk, Punch, Kick), o Animator Controller e a Kat na cena aberta.
/// Roda sozinho uma vez quando o controller ainda não existe; depois, use o menu
/// "Kitty Kat > Montar Kat (animações + cena)" para refazer.
/// </summary>
[InitializeOnLoad]
public static class KatSetup
{
    const string SpritesDir = "Assets/Sprites/";
    const string AnimDir = "Assets/Animations/Kat";
    const string ControllerPath = AnimDir + "/Kat.controller";

    const string IdleSheet = "Cartela de Animação da Gatinha Fofa.png";
    const string WalkSheet = "Sprite sheet de gatinha kawaii caminhando.png";
    const string PunchSheet = "Gatinha Mágica em Seis Golpes.png";
    const string KickSheet = "Sprite sheet de chute voadora felina.png";

    static KatSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!PrecisaMontar()) return;
            Build();
        };
    }

    const string ArtDir = "Assets/Sprites/Cenario/";
    const string HurtSheet = "Kitty Kat_ Impacto e Recuperação.png";
    const string DeadSheet = "Sequência de Queda da Gatinha Fofa.png";

    static bool PrecisaMontar()
    {
        if (!File.Exists(ControllerPath)) return true;
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (ctrl == null || !ctrl.parameters.Any(p => p.name == "Die")) return true;
        var scene = EditorSceneManager.GetActiveScene();
        return scene.IsValid() && scene.name == "SampleScene" && GameObject.Find("Cenario") == null;
    }

    [MenuItem("Kitty Kat/Montar Kat (animações + cena)")]
    public static void Build()
    {
        if (LoadSprites(IdleSheet).Length < 2 || LoadSprites(WalkSheet).Length < 2 ||
            LoadSprites(PunchSheet).Length < 2 || LoadSprites(KickSheet).Length < 2 ||
            LoadSprites(HurtSheet).Length < 2 || LoadSprites(DeadSheet).Length < 2)
        {
            Debug.LogError("[KatSetup] Os PNGs em Assets/Sprites ainda não estão fatiados (Sprite Mode = Multiple). Nada foi criado.");
            return;
        }

        EnsureFolder("Assets/Animations");
        EnsureFolder(AnimDir);

        var idle = MakeClip("Idle", IdleSheet, 6f, true);
        var walk = MakeClip("Walk", WalkSheet, 10f, true);
        var punch = MakeClip("Punch", PunchSheet, 14f, false);
        var kick = MakeClip("Kick", KickSheet, 14f, false);
        // Impacto: o quadro 0 é a pose de luta, então o dano usa do 1 ao 5.
        var hurt = MakeClip("Hurt", HurtSheet, 10f, false, 1);
        var dead = MakeClip("Dead", DeadSheet, 8f, false);

        if (File.Exists(ControllerPath)) AssetDatabase.DeleteAsset(ControllerPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("Punch", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Kick", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        var sm = ctrl.layers[0].stateMachine;
        var sIdle = sm.AddState("Idle", new Vector3(300, 0));
        var sWalk = sm.AddState("Walk", new Vector3(300, 120));
        var sPunch = sm.AddState("Punch", new Vector3(600, -60));
        var sKick = sm.AddState("Kick", new Vector3(600, 180));
        var sHurt = sm.AddState("Hurt", new Vector3(0, 300));
        var sDead = sm.AddState("Dead", new Vector3(300, 360));
        sIdle.motion = idle; sWalk.motion = walk; sPunch.motion = punch; sKick.motion = kick;
        sHurt.motion = hurt; sDead.motion = dead;
        sm.defaultState = sIdle;

        Instant(sIdle, sWalk).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        Instant(sWalk, sIdle).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        foreach (var from in new[] { sIdle, sWalk })
        {
            Instant(from, sPunch).AddCondition(AnimatorConditionMode.If, 0, "Punch");
            Instant(from, sKick).AddCondition(AnimatorConditionMode.If, 0, "Kick");
        }
        var toHurt = sm.AddAnyStateTransition(sHurt);
        toHurt.canTransitionToSelf = false; toHurt.hasExitTime = false; toHurt.hasFixedDuration = true; toHurt.duration = 0f;
        toHurt.AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        var toDead = sm.AddAnyStateTransition(sDead);
        toDead.canTransitionToSelf = false; toDead.hasExitTime = false; toDead.hasFixedDuration = true; toDead.duration = 0f;
        toDead.AddCondition(AnimatorConditionMode.If, 0, "Die");

        foreach (var attack in new[] { sPunch, sKick, sHurt })
        {
            var back = attack.AddTransition(sIdle);
            back.hasExitTime = true;
            back.exitTime = 1f;
            back.hasFixedDuration = true;
            back.duration = 0f;
        }

        AssetDatabase.SaveAssets();
        PlaceKat(ctrl, LoadSprites(IdleSheet)[0]);
        BuildScenery();
        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!string.IsNullOrEmpty(scene.path)) EditorSceneManager.SaveScene(scene);
        Debug.Log("[KatSetup] Kat montada com cenário, coletáveis e inimigos. A/D ou setas andam, J/Z soca, K/X chuta, R recomeça.");
    }

    static AnimatorStateTransition Instant(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.hasFixedDuration = true;
        t.duration = 0f;
        return t;
    }

    static Sprite[] LoadSprites(string file)
    {
        return AssetDatabase.LoadAllAssetsAtPath(SpritesDir + file)
            .OfType<Sprite>()
            .OrderBy(s => FrameIndex(s.name))
            .ToArray();
    }

    static int FrameIndex(string name)
    {
        int i = name.LastIndexOf('_');
        return i >= 0 && int.TryParse(name.Substring(i + 1), out var n) ? n : 0;
    }

    static AnimationClip MakeClip(string name, string sheet, float fps, bool loop, int firstFrame = 0)
    {
        string path = $"{AnimDir}/Kat_{name}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.frameRate = fps;

        var sprites = LoadSprites(sheet).Skip(firstFrame).ToArray();
        // Um quadro extra no fim repete o último sprite, para ele durar 1/fps como os outros.
        var keys = new ObjectReferenceKeyframe[sprites.Length + 1];
        for (int i = 0; i < sprites.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[i] };
        keys[sprites.Length] = new ObjectReferenceKeyframe { time = sprites.Length / fps, value = sprites[sprites.Length - 1] };

        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    static void PlaceKat(RuntimeAnimatorController ctrl, Sprite firstIdle)
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.IsValid()) return;

        var kat = GameObject.Find("Kat");
        if (kat == null)
        {
            kat = new GameObject("Kat");
            kat.transform.position = new Vector3(0f, -3.5f, 0f);
            kat.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
            Undo.RegisterCreatedObjectUndo(kat, "Criar Kat");
        }

        var sr = kat.GetComponent<SpriteRenderer>();
        if (sr == null) sr = kat.AddComponent<SpriteRenderer>();
        sr.sprite = firstIdle;
        sr.sortingOrder = 10;

        var anim = kat.GetComponent<Animator>();
        if (anim == null) anim = kat.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        if (kat.GetComponent<KatController>() == null) kat.AddComponent<KatController>();
        if (kat.GetComponent<HudKat>() == null) kat.AddComponent<HudKat>();
    }

    static Sprite ConfigureArt(string file, float ppu, SpriteAlignment align)
    {
        string path = ArtDir + file;
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) { Debug.LogError("[KatSetup] Imagem não encontrada: " + path); return null; }
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = ppu;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        var settings = new TextureImporterSettings();
        imp.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)align;
        imp.SetTextureSettings(settings);
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static GameObject Recreate(string name)
    {
        var old = GameObject.Find(name);
        if (old != null) Object.DestroyImmediate(old);
        var go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, "Criar " + name);
        return go;
    }

    static GameObject SpriteObject(string name, Transform parent, Sprite sprite, Vector3 pos, float scale, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(scale, scale, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return go;
    }

    static void BuildScenery()
    {
        // O fundo tem 1920x1080 px; com 108 px por unidade ele cobre a câmera (tamanho 5, 16:9)
        // e a linha da grama fica em y = -3.5, onde estão os pés da Kat.
        var fundo = ConfigureArt("Fundo.png", 108f, SpriteAlignment.Center);
        var estrela = ConfigureArt("Estrela.png", 100f, SpriteAlignment.Center);
        var coracao = ConfigureArt("Coracao.png", 100f, SpriteAlignment.Center);
        var slime = ConfigureArt("Inimigo.png", 100f, SpriteAlignment.BottomCenter);
        if (fundo == null || estrela == null || coracao == null || slime == null) return;

        var cenario = Recreate("Cenario");
        SpriteObject("Fundo", cenario.transform, fundo, Vector3.zero, 1f, -100);

        var coletaveis = Recreate("Coletaveis");
        float[] estrelasX = { -5.5f, -2.5f, 2.5f, 5.5f };
        foreach (var x in estrelasX)
        {
            var go = SpriteObject("Estrela", coletaveis.transform, estrela, new Vector3(x, -2.4f, 0f), 0.5f, 5);
            go.AddComponent<Coletavel>().tipo = Coletavel.Tipo.Estrela;
        }
        var cor = SpriteObject("Coracao", coletaveis.transform, coracao, new Vector3(0f, -1.2f, 0f), 0.5f, 5);
        cor.AddComponent<Coletavel>().tipo = Coletavel.Tipo.Coracao;

        var inimigos = Recreate("Inimigos");
        var a = SpriteObject("Slime A", inimigos.transform, slime, new Vector3(-4.5f, -3.5f, 0f), 0.7f, 8);
        var ia = a.AddComponent<InimigoSlime>();
        ia.patrulhaEsquerda = -7f; ia.patrulhaDireita = -2f;
        var b = SpriteObject("Slime B", inimigos.transform, slime, new Vector3(4.5f, -3.5f, 0f), 0.7f, 8);
        var ib = b.AddComponent<InimigoSlime>();
        ib.patrulhaEsquerda = 2f; ib.patrulhaDireita = 7f; ib.velocidade = 1.6f;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
