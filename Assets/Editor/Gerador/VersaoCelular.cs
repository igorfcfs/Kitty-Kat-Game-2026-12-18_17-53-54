using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Versão para celular, em cima dos prefabs e cenas que JÁ EXISTEM (não recria nada; pode rodar de novo):
/// põe os botões de toque no HUD, adapta os textos e as telas e ajusta o projeto para Android.
/// </summary>
public static class VersaoCelular
{
    const string Pasta = "Assets/Sprites/Toque/", PrefabsUI = "Assets/Prefabs/UI/";
    const string IdAndroid = "com.igorfcfs.kittykat";
    public const string Apk = "Builds/KittyKat.apk";

    /// <summary>Texto da cena → o que aparece no celular.</summary>
    static readonly Dictionary<string, string> Textos = new Dictionary<string, string>
    {
        { "Mouse, setas ou controle para escolher · Enter ou clique para confirmar", "Toque em JOGAR para começar" },
        { "Escolha a fase com o mouse, setas ou controle · Enter ou clique para entrar · Esc: título", "Toque em uma fase para entrar" },
        { "Aperte PULAR ou clique para continuar", "Toque em CONTINUAR" },
        { "Pular (Esc)", "Pular" },
        { "Esc volta", "" },
    };

    [MenuItem("Kitty Kat/Celular/Preparar (botões de toque, telas e Android)")]
    public static void Preparar()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string aberta = SceneManager.GetActiveScene().path;
        ImportarSprites();
        Editar("HUD_Fase", Hud);
        Editar("PainelOpcoes", AdaptarTextos);
        foreach (var c in EditorBuildSettings.scenes.Where(c => c.enabled && !c.path.Contains("/Fases/"))) Cena(c.path);
        ConfigurarProjeto();
        AssetDatabase.SaveAssets();
        if (!string.IsNullOrEmpty(aberta) && File.Exists(aberta)) EditorSceneManager.OpenScene(aberta);
        Debug.Log("[Celular] Pronto: botões de toque no HUD, telas adaptadas e projeto configurado para Android.");
    }

    [MenuItem("Kitty Kat/Celular/Refazer botões de toque (apaga ajustes feitos neles)")]
    public static void RefazerBotoes()
    {
        Editar("HUD_Fase", raiz =>
        {
            var ct = raiz.GetComponentInChildren<ControlesToque>(true);
            if (ct != null) UnityEngine.Object.DestroyImmediate(ct.gameObject);
        });
        Preparar();
    }

    // ------------------------------------------------------------------ sprites

    static void ImportarSprites()
    {
        AssetDatabase.Refresh();
        foreach (var arq in Directory.GetFiles(Pasta, "*.png"))
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(arq.Replace('\\', '/'));
            if (imp.textureType == TextureImporterType.Sprite && imp.spriteImportMode == SpriteImportMode.Single) continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = !Path.GetFileName(arq).StartsWith("icone");
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
        }
    }

    static Sprite S(string nome)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(Pasta + nome + ".png");
        if (s == null) throw new FileNotFoundException("Falta o desenho " + Pasta + nome + ".png");
        return s;
    }

    // ------------------------------------------------------------------ prefabs

    static void Editar(string prefab, Action<GameObject> acao)
    {
        string caminho = PrefabsUI + prefab + ".prefab";
        var raiz = PrefabUtility.LoadPrefabContents(caminho);
        try { acao(raiz); PrefabUtility.SaveAsPrefabAsset(raiz, caminho); }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }

    static void Hud(GameObject raiz)
    {
        AdaptarCanvas(raiz);
        AdaptarTextos(raiz);
        var hud = raiz.transform.Find("HUD");
        ComAreaSegura(hud.gameObject);
        if (raiz.GetComponentInChildren<ControlesToque>(true) != null) return; // já tem: respeita o que foi editado à mão

        var go = UIK.Novo("ControlesToque", raiz.transform);
        UIK.Esticar(go);
        go.transform.SetSiblingIndex(hud.GetSiblingIndex() + 1); // atrás de diálogos e painéis
        go.AddComponent<AreaSegura>();
        var ct = go.AddComponent<ControlesToque>();
        var grupo = UIK.Novo("Botoes", go.transform);
        UIK.Esticar(grupo);
        ct.grupo = grupo.AddComponent<CanvasGroup>();
        ct.grupo.blocksRaycasts = false;
        ct.grupo.interactable = false;
        ct.grupo.alpha = ct.opacidade;

        var t = grupo.transform;
        ct.esquerda.area = Botao(t, "Esquerda", false, "toque_seta", 180f, UIK.BaixoEsq, new Vector2(135f, 140f), 195f);
        ct.direita.area = Botao(t, "Direita", false, "toque_seta", 0f, UIK.BaixoEsq, new Vector2(350f, 140f), 195f);
        ct.baixo.area = Botao(t, "Baixo", false, "toque_seta", -90f, UIK.BaixoEsq, new Vector2(540f, 115f), 145f);
        ct.pular.area = Botao(t, "Pular", true, "toque_seta", 90f, UIK.BaixoDir, new Vector2(-160f, 155f), 235f, "PULAR");
        ct.soco.area = Botao(t, "Soco", false, "toque_pata", 0f, UIK.BaixoDir, new Vector2(-390f, 130f), 185f, "SOCO");
        ct.chute.area = Botao(t, "Chute", false, "toque_chute", 0f, UIK.BaixoDir, new Vector2(-600f, 130f), 185f, "CHUTE");
        grupo.SetActive(false);
    }

    static RectTransform Botao(Transform pai, string nome, bool rosa, string icone, float giro, Vector2 ancora, Vector2 pos, float tam, string rotulo = null)
    {
        var b = UIK.Img(pai, nome, S(rosa ? "toque_botao_rosa" : "toque_botao"), ancora, pos, new Vector2(tam, tam));
        float lado = tam * (rotulo == null ? 0.62f : 0.5f);
        var i = UIK.Img(b.transform, "Desenho", S(icone), UIK.Centro, new Vector2(0f, rotulo == null ? 0f : tam * 0.1f), new Vector2(lado, lado));
        i.transform.localRotation = Quaternion.Euler(0f, 0f, giro);
        if (rotulo != null) UIK.Txt(b.transform, "Nome", rotulo, Mathf.RoundToInt(tam * 0.165f), Color.white, UIK.Centro, new Vector2(0f, -tam * 0.25f), new Vector2(tam, tam * 0.25f), TextAnchor.MiddleCenter, 3f);
        return b.rectTransform;
    }

    // ------------------------------------------------------------------ telas

    static void Cena(string caminho)
    {
        var cena = EditorSceneManager.OpenScene(caminho);
        foreach (var raiz in cena.GetRootGameObjects())
        {
            AdaptarTextos(raiz);
            // em telas largas o mapa cresce e o título no meio cobria as fases 2 e 3: vai para o lado do botão TÍTULO
            if (caminho.EndsWith(Fluxo.Mapa + ".unity"))
                foreach (var g in raiz.GetComponentsInChildren<Graphic>(true))
                    if (g.name == "Titulo" || g.name == "Placa do titulo")
                    {
                        UIK.Pos(g.gameObject, UIK.TopoEsq, new Vector2(585f, -70f), new Vector2(490f, 90f));
                        if (g is Text t) t.fontSize = 48;
                        ComAreaSegura(g.gameObject);
                    }
            foreach (var c in raiz.GetComponentsInChildren<Canvas>(true))
            {
                AdaptarCanvas(c.gameObject);
                // botões e textos soltos nos cantos não podem ficar embaixo do recorte da câmera
                foreach (Transform f in c.transform)
                {
                    var rt = f as RectTransform;
                    bool canto = rt != null && rt.anchorMin == rt.anchorMax && (rt.anchorMin.x == 0f || rt.anchorMin.x == 1f);
                    if (canto && (f.GetComponent<Button>() != null || f.GetComponent<Text>() != null)) ComAreaSegura(f.gameObject);
                }
            }
        }
        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }

    /// <summary>Em telas mais quadradas que 16:9 (tablet) a interface encolhe para caber; nas largas nada muda.</summary>
    static void AdaptarCanvas(GameObject go)
    {
        var sc = go.GetComponent<CanvasScaler>();
        if (sc != null) sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    }

    static void ComAreaSegura(GameObject go)
    {
        if (go.GetComponent<AreaSegura>() == null) go.AddComponent<AreaSegura>();
    }

    static void AdaptarTextos(GameObject raiz)
    {
        foreach (var t in raiz.GetComponentsInChildren<Text>(true))
        {
            if (!Textos.TryGetValue(t.text, out var novo) || t.GetComponent<TextoPorAparelho>() != null) continue;
            t.gameObject.AddComponent<TextoPorAparelho>().textoToque = novo;
        }
    }

    // ------------------------------------------------------------------ projeto

    static void ConfigurarProjeto()
    {
        // só deitado. O nome do produto e da empresa ficam como estão: mudar apagaria o progresso salvo no PC.
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        var android = NamedBuildTarget.Android;
        if (PlayerSettings.GetApplicationIdentifier(android).Contains("DefaultCompany")) PlayerSettings.SetApplicationIdentifier(android, IdAndroid);
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        var icone = AssetDatabase.LoadAssetAtPath<Texture2D>(Pasta + "icone.png");
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icone }, IconKind.Any);
        foreach (var tipo in PlayerSettings.GetSupportedIconKinds(android))
        {
            var lista = PlayerSettings.GetPlatformIcons(android, tipo);
            foreach (var i in lista)
            {
                if (i.maxLayerCount > 1)
                {
                    i.SetTexture(AssetDatabase.LoadAssetAtPath<Texture2D>(Pasta + "icone_fundo.png"), 0);
                    i.SetTexture(AssetDatabase.LoadAssetAtPath<Texture2D>(Pasta + "icone_frente.png"), 1);
                }
                else i.SetTexture(icone, 0);
            }
            PlayerSettings.SetPlatformIcons(android, tipo, lista);
        }
    }

    // ------------------------------------------------------------------ aplicativo

    [MenuItem("Kitty Kat/Celular/Gerar APK para testar no Android")]
    public static void GerarApk()
    {
        bool ok = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android);
        if (!ok) Debug.LogError("[Celular] Falta o Android Build Support: Unity Hub > Installs > engrenagem > Add modules > Android Build Support (com OpenJDK e SDK/NDK).");
        else
        {
            ConfigurarProjeto();
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory(Path.GetDirectoryName(Apk));
            EditorUserBuildSettings.buildAppBundle = false;
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(c => c.enabled).Select(c => c.path).ToArray(),
                locationPathName = Apk,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
            });
            ok = r.summary.result == BuildResult.Succeeded;
            string msg = $"[Celular] APK: {r.summary.result}, {r.summary.totalSize / 1048576} MB, {r.summary.totalErrors} erros, {Path.GetFullPath(Apk)}";
            if (ok) Debug.Log(msg); else Debug.LogError(msg);
        }
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        else if (ok) EditorUtility.RevealInFinder(Apk);
    }
}
