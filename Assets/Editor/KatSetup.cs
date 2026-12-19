using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Monta o protótipo inteiro:
///  1. animações da Kat (Idle, Walk, Jump com a Cartela de Amor, Punch, Kick, Hurt, Dead, Celebrate) e o Kat.controller;
///  2. importação da arte provisória (Assets/Sprites/Provisorio) e da fonte (Assets/Fonts);
///  3. Assets/Resources/KatArt.asset com tudo o que o jogo carrega (inclusive a música-tema de Assets/Audio);
///  4. as cenas (Assets/Scenes) e os prefabs (Assets/Prefabs), pelo <see cref="GeradorCenas"/>.
/// Roda sozinho quando o KatArt ou as cenas ainda não existem; depois, edite as cenas no Unity.
/// </summary>
[InitializeOnLoad]
public static class KatSetup
{
    const string SpritesDir = "Assets/Sprites/";
    const string ProvDir = "Assets/Sprites/Provisorio/";
    const string CenarioDir = "Assets/Sprites/Cenario/";
    const string AnimDir = "Assets/Animations/Kat";
    const string ControllerPath = AnimDir + "/Kat.controller";
    const string ArtPath = "Assets/Resources/KatArt.asset";
    const string FontPath = "Assets/Fonts/Fredoka-SemiBold.ttf";
    const string AudioDir = "Assets/Audio";

    const string IdleSheet = "Cartela de Animação da Gatinha Fofa.png";
    const string WalkSheet = "Sprite sheet de gatinha kawaii caminhando.png";
    const string PunchSheet = "Gatinha Mágica em Seis Golpes.png";
    const string KickSheet = "Sprite sheet de chute voadora felina.png";
    const string HurtSheet = "Kitty Kat_ Impacto e Recuperação.png";
    const string DeadSheet = "Sequência de Queda da Gatinha Fofa.png";
    const string AmorSheet = "Cartela de Amor do Gatinho Fofo.png";

    // Arte provisória com o pivô nos pés (personagens e objetos de chão). O resto fica centralizado.
    static readonly HashSet<string> PivoNaBase = new HashSet<string>
    {
        "ninja_vermelho", "ninja_azul", "ninja_roxo", "ninja_vergonha", "sombrinha", "mestra", "mestra_clone",
        "vovo", "pipoca", "pipoca_triste", "gatinho", "lenhador", "grudinho_cola", "ratobo", "ratobo_sem_capacete",
        "corvo", "pombo", "cao", "cao_tonto", "robo", "barao", "checkpoint", "checkpoint_on", "placa"
    };

    // Plataformas: esticadas em 9 fatias (Sliced).
    static readonly Dictionary<string, Vector4> Bordas = new Dictionary<string, Vector4>
    {
        { "chao_campos", new Vector4(40, 40, 40, 44) }, { "chao_bosque", new Vector4(40, 40, 40, 44) },
        { "chao_telhado", new Vector4(40, 40, 40, 44) }, { "chao_torre", new Vector4(40, 40, 40, 44) },
        { "chao_escritorio", new Vector4(40, 40, 40, 44) }, { "arquivo", new Vector4(30, 30, 30, 30) },
        { "nuvem", new Vector4(44, 30, 44, 50) }, { "nuvem_azul", new Vector4(44, 30, 44, 50) },
        { "nuvem_cinza", new Vector4(44, 30, 44, 50) }, { "marshmallow", new Vector4(44, 30, 44, 50) },
        { "galho", new Vector4(30, 18, 30, 18) }, { "varal", new Vector4(30, 18, 30, 18) },
        { "prateleira", new Vector4(30, 18, 30, 18) }, { "nuvem_fina", new Vector4(30, 18, 30, 18) },
        { "esteira", new Vector4(30, 18, 30, 18) }, { "elevador", new Vector4(30, 18, 30, 18) },
    };

    // Interface: 9 fatias para os painéis e botões esticarem sem deformar os cantos (ppu 100).
    static readonly Dictionary<string, Vector4> BordasUI = new Dictionary<string, Vector4>
    {
        { "ui_painel", new Vector4(48, 48, 48, 48) }, { "ui_botao", new Vector4(50, 50, 50, 50) },
        { "ui_botao_foco", new Vector4(50, 50, 50, 50) }, { "ui_balao", new Vector4(40, 40, 40, 40) },
    };

    static KatSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!File.Exists(ArtPath))
            {
                Debug.Log("[KatSetup] Primeira vez: montando o jogo completo...");
                MontarTudo();
            }
            else if (!File.Exists(GeradorCenas.CaminhoTitulo))
            {
                Debug.Log("[KatSetup] Cenas ainda não existem: gerando cenas e prefabs...");
                ImportarArte();
                GeradorCenas.Gerar();
            }
        };
    }

    [MenuItem("Kitty Kat/Montar jogo completo (arte, animações, cenas)", priority = 0)]
    public static void MontarTudo()
    {
        if (!MontarAnimacoes()) return;
        ImportarArte();
        var art = CriarKatArt();
        if (art == null) return;
        AssetDatabase.SaveAssets();
        GeradorCenas.Gerar();
        Debug.Log("[KatSetup] Jogo montado! Abra Assets/Scenes/Menus/00_Titulo e aperte Play. Controles: setas/A-D andar, Espaço pular, J/Z soco, K/X chute, Esc pausa. " +
                  "Música-tema: " + (art.tema != null ? art.tema.name : "NENHUMA (coloque um .mp3/.wav/.ogg em Assets/Audio e rode o menu de novo)"));
    }

    // ------------------------------------------------------------------ animações

    [MenuItem("Kitty Kat/Refazer só as animações da Kat")]
    public static bool MontarAnimacoes()
    {
        foreach (var f in new[] { IdleSheet, WalkSheet, PunchSheet, KickSheet, HurtSheet, DeadSheet, AmorSheet })
        {
            if (LoadSprites(SpritesDir + f).Length < 2)
            {
                Debug.LogError("[KatSetup] O PNG '" + f + "' em Assets/Sprites não está fatiado (Sprite Mode = Multiple). Nada foi criado.");
                return false;
            }
        }

        EnsureFolder("Assets/Animations");
        EnsureFolder(AnimDir);

        var idle = MakeClip("Idle", LoadSprites(SpritesDir + IdleSheet), 6f, true);
        var walk = MakeClip("Walk", LoadSprites(SpritesDir + WalkSheet), 12f, true);
        var punch = MakeClip("Punch", LoadSprites(SpritesDir + PunchSheet), 14f, false);
        var kick = MakeClip("Kick", LoadSprites(SpritesDir + KickSheet), 14f, false);
        // Impacto: o quadro 0 é a pose de luta, então o dano usa do 1 ao 5.
        var hurt = MakeClip("Hurt", LoadSprites(SpritesDir + HurtSheet).Skip(1).ToArray(), 12f, false);
        var dead = MakeClip("Dead", LoadSprites(SpritesDir + DeadSheet), 8f, false);
        var amor = LoadSprites(SpritesDir + AmorSheet);
        // Pulo: o KatController troca o quadro pela velocidade vertical (subida 3, topo 4, queda 5).
        var jump = MakeClip("Jump", new[] { amor[3] }, 12f, true);
        var celebrate = MakeClip("Celebrate", amor, 8f, true);

        if (File.Exists(ControllerPath)) AssetDatabase.DeleteAsset(ControllerPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("NoAr", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Punch", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Kick", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Die", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Comemorar", AnimatorControllerParameterType.Trigger);

        var sm = ctrl.layers[0].stateMachine;
        var sIdle = sm.AddState("Idle", new Vector3(300, 0));
        var sWalk = sm.AddState("Walk", new Vector3(300, 120));
        var sJump = sm.AddState("Jump", new Vector3(0, 60));
        var sPunch = sm.AddState("Punch", new Vector3(600, -60));
        var sKick = sm.AddState("Kick", new Vector3(600, 180));
        var sHurt = sm.AddState("Hurt", new Vector3(0, 300));
        var sDead = sm.AddState("Dead", new Vector3(300, 360));
        var sCel = sm.AddState("Celebrate", new Vector3(600, 360));
        sIdle.motion = idle; sWalk.motion = walk; sJump.motion = jump; sPunch.motion = punch; sKick.motion = kick;
        sHurt.motion = hurt; sDead.motion = dead; sCel.motion = celebrate;
        sm.defaultState = sIdle;

        Instant(sIdle, sWalk).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        Instant(sWalk, sIdle).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        Instant(sIdle, sJump).AddCondition(AnimatorConditionMode.If, 0, "NoAr");
        Instant(sWalk, sJump).AddCondition(AnimatorConditionMode.If, 0, "NoAr");
        Instant(sJump, sIdle).AddCondition(AnimatorConditionMode.IfNot, 0, "NoAr");
        foreach (var from in new[] { sIdle, sWalk, sJump })
        {
            Instant(from, sPunch).AddCondition(AnimatorConditionMode.If, 0, "Punch");
            Instant(from, sKick).AddCondition(AnimatorConditionMode.If, 0, "Kick");
        }
        AnyState(sm, sHurt, "Hurt");
        AnyState(sm, sDead, "Die");
        AnyState(sm, sCel, "Comemorar");

        foreach (var s in new[] { sPunch, sKick, sHurt })
        {
            var back = s.AddTransition(sIdle);
            back.hasExitTime = true;
            back.exitTime = 1f;
            back.hasFixedDuration = true;
            back.duration = 0f;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[KatSetup] Animações da Kat prontas: Idle, Walk, Jump, Punch, Kick, Hurt, Dead, Celebrate.");
        return true;
    }

    static void AnyState(AnimatorStateMachine sm, AnimatorState to, string trigger)
    {
        var t = sm.AddAnyStateTransition(to);
        t.canTransitionToSelf = false;
        t.hasExitTime = false;
        t.hasFixedDuration = true;
        t.duration = 0f;
        t.AddCondition(AnimatorConditionMode.If, 0, trigger);
    }

    static AnimatorStateTransition Instant(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.hasFixedDuration = true;
        t.duration = 0f;
        return t;
    }

    static Sprite[] LoadSprites(string path)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<Sprite>()
            .OrderBy(s => FrameIndex(s.name))
            .ToArray();
    }

    static int FrameIndex(string name)
    {
        int i = name.LastIndexOf('_');
        return i >= 0 && int.TryParse(name.Substring(i + 1), out var n) ? n : 0;
    }

    static AnimationClip MakeClip(string name, Sprite[] sprites, float fps, bool loop)
    {
        string path = $"{AnimDir}/Kat_{name}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.frameRate = fps;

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

    // ------------------------------------------------------------------ arte provisória

    static void ImportarArte()
    {
        if (!AssetDatabase.IsValidFolder(ProvDir.TrimEnd('/')))
        {
            Debug.LogError("[KatSetup] Pasta " + ProvDir + " não encontrada.");
            return;
        }
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ProvDir.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string nome = Path.GetFileNameWithoutExtension(path);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;
            bool borda = Bordas.TryGetValue(nome, out var b);
            bool bordaUI = BordasUI.TryGetValue(nome, out var bu);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = borda ? 128f : 100f;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.maxTextureSize = 2048;
            imp.wrapMode = TextureWrapMode.Clamp;
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteAlignment = (int)(PivoNaBase.Contains(nome) ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            s.spriteMeshType = borda || bordaUI ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
            if (borda) s.spriteBorder = b;
            if (bordaUI) s.spriteBorder = bu;
            imp.SetTextureSettings(s);
            imp.SaveAndReimport();
        }

        // arte do cenário que já existia
        ConfigurarSimples(CenarioDir + "Estrela.png", SpriteAlignment.Center);
        ConfigurarSimples(CenarioDir + "Coracao.png", SpriteAlignment.Center);
        ConfigurarSimples(CenarioDir + "Inimigo.png", SpriteAlignment.BottomCenter);
    }

    static void ConfigurarSimples(string path, SpriteAlignment a)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteAlignment = (int)a;
        imp.SetTextureSettings(s);
        imp.SaveAndReimport();
    }

    static KatArt CriarKatArt()
    {
        EnsureFolder("Assets/Resources");
        var art = AssetDatabase.LoadAssetAtPath<KatArt>(ArtPath);
        if (art == null)
        {
            art = ScriptableObject.CreateInstance<KatArt>();
            AssetDatabase.CreateAsset(art, ArtPath);
        }
        art.katController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        art.idle = LoadSprites(SpritesDir + IdleSheet);
        art.andar = LoadSprites(SpritesDir + WalkSheet);
        art.amor = LoadSprites(SpritesDir + AmorSheet);
        art.impacto = LoadSprites(SpritesDir + HurtSheet);
        art.queda = LoadSprites(SpritesDir + DeadSheet);
        art.soco = LoadSprites(SpritesDir + PunchSheet);
        art.chute = LoadSprites(SpritesDir + KickSheet);
        art.estrela = AssetDatabase.LoadAssetAtPath<Sprite>(CenarioDir + "Estrela.png");
        art.coracao = AssetDatabase.LoadAssetAtPath<Sprite>(CenarioDir + "Coracao.png");
        art.grudinho = AssetDatabase.LoadAssetAtPath<Sprite>(CenarioDir + "Inimigo.png");

        art.pecas = new List<Sprite>();
        foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { ProvDir.TrimEnd('/') }))
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
            if (sp != null && !art.pecas.Contains(sp)) art.pecas.Add(sp);
        }

        art.fonte = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (art.fonte == null) Debug.LogWarning("[KatSetup] Fonte não encontrada em " + FontPath + " (o jogo usa a fonte padrão).");

        // Música-tema: o primeiro áudio da pasta Assets/Audio. Os slots por fase ficam como estão.
        if (art.tema == null && AssetDatabase.IsValidFolder(AudioDir))
        {
            var guid = AssetDatabase.FindAssets("t:AudioClip", new[] { AudioDir }).FirstOrDefault();
            if (guid != null) art.tema = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid));
        }
        if (art.musicaDaFase == null || art.musicaDaFase.Length != 6) art.musicaDaFase = new AudioClip[6];

        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssets();
        Debug.Log("[KatSetup] KatArt pronto: " + art.pecas.Count + " peças de arte provisória.");
        return art;
    }

    // ------------------------------------------------------------------ cena

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
