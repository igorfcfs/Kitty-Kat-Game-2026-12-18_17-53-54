using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Coloca a arte pintada nas cenas e prefabs que JÁ EXISTEM, sem recriar nada: posições, tamanhos de colisão e
/// tudo o que foi editado à mão continua igual. Só mexe em sprites, camadas de fundo e enfeites
/// (grupos "Fundo pintado" e "Enfeites pintados"), que depois podem ser editados normalmente.
/// Pode rodar de novo quando quiser: menu Kitty Kat > Aplicar arte pintada.
/// </summary>
[InitializeOnLoad]
public static class ArtePintada
{
    const string Pecas = "Assets/Sprites/Provisorio/", Cenario = "Assets/Sprites/Cenario/", Camadas = "Assets/Sprites/Camadas/";
    const string Marca = "arte-pintada-v1", GrupoFundo = "Fundo pintado", GrupoEnfeites = "Enfeites pintados";
    const float LarguraCamada = 24f;

    static ArtePintada()
    {
        EditorApplication.delayCall += () =>
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!File.Exists(GeradorCenas.CaminhoTitulo) || !File.Exists(Camadas + "ceu_campos.png")) return;
            var imp = AssetImporter.GetAtPath(Camadas + "ceu_campos.png");
            if (imp != null && imp.userData != Marca) AplicarPeloMenu();
        };
    }

    [MenuItem("Kitty Kat/Aplicar arte pintada (mantém as cenas)")]
    public static void AplicarPeloMenu()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string aberta = SceneManager.GetActiveScene().path;
        try
        {
            AssetDatabase.Refresh();
            Importar();
            AplicarEmTudo();
        }
        finally { EditorUtility.ClearProgressBar(); }
        if (!string.IsNullOrEmpty(aberta) && File.Exists(aberta)) EditorSceneManager.OpenScene(aberta);
    }

    /// <summary>Prefabs e depois todas as cenas.</summary>
    public static void AplicarEmTudo()
    {
        EditorUtility.DisplayProgressBar("Arte pintada", "Prefabs...", 0.35f);
        Inimigos();
        Hud();
        Dialogos();
        AssetDatabase.SaveAssets();
        for (int n = 1; n <= 6; n++)
        {
            EditorUtility.DisplayProgressBar("Arte pintada", Fluxo.NomesFases[n], 0.4f + n * 0.08f);
            CenaDaFase(n);
        }
        Mapa();
        var ceu = AssetImporter.GetAtPath(Camadas + "ceu_campos.png");
        ceu.userData = Marca;
        ceu.SaveAndReimport();
        Debug.Log("[ArtePintada] Pronto: arte pintada aplicada nos prefabs, nas 6 fases e no mapa.");
    }

    // ------------------------------------------------------------------ importação

    class Regra { public float altura; public Vector2 pivo = new Vector2(0.5f, 0.5f); public Vector4 borda; public bool fatias, repetir; }

    /// <summary>Altura de cada desenho em unidades do Unity (escala 1). Bordas em unidades: esquerda, baixo, direita, cima.</summary>
    static readonly Dictionary<string, Regra> Regras = MontarRegras();

    static Dictionary<string, Regra> MontarRegras()
    {
        var r = new Dictionary<string, Regra>();
        void Pe(float altura, params string[] nomes) { foreach (var n in nomes) r[n] = new Regra { altura = altura, pivo = new Vector2(0.5f, 0f) }; }
        void Meio(float altura, params string[] nomes) { foreach (var n in nomes) r[n] = new Regra { altura = altura }; }
        void Fatia(float altura, Vector4 borda, bool repetir, params string[] nomes)
        { foreach (var n in nomes) r[n] = new Regra { altura = altura, borda = borda, repetir = repetir, fatias = true }; }

        // personagens (pivô nos pés)
        Pe(2.56f, "ninja_vermelho", "ninja_azul", "ninja_roxo", "ninja_vergonha", "sombrinha", "vovo", "pipoca", "pipoca_triste",
            "gatinho", "lenhador", "robo", "cao", "cao_0", "cao_1", "cao_2", "cao_3", "cao_tonto", "cao_tonto_0", "cao_tonto_1", "checkpoint", "checkpoint_on");
        Pe(3.2f, "mestra", "mestra_clone");
        Pe(1.8f, "Inimigo");
        Pe(2.2f, "grudinho_cola");
        foreach (var n in new[] { "ratobo", "ratobo_sem_capacete" })
            Pe(2.4f, n, n + "_0", n + "_1", n + "_2", n + "_3");
        foreach (var n in new[] { "corvo", "corvo_0", "corvo_1", "corvo_2" }) r[n] = new Regra { altura = 2.2f, pivo = new Vector2(0.5f, 0.12f) };
        foreach (var n in new[] { "pombo", "pombo_0", "pombo_1", "pombo_2" }) r[n] = new Regra { altura = 2.5f, pivo = new Vector2(0.5f, 0.05f) };
        r["ninja_olhos"] = new Regra { altura = 0.64f, pivo = new Vector2(0.5f, -1.2f) }; // na altura do rosto do ninja

        // objetos
        Pe(1.92f, "placa");
        Meio(1.28f, "shuriken", "fumaca", "laco", "novelo_bloco", "pastas", "cogumelo", "grampeador", "carimbo", "nuvem_fundo");
        Meio(1f, "sombra_suave");
        Meio(1.6f, "Estrela", "Coracao");
        Meio(1.92f, "novelo", "sino", "caixa_vidro", "dirigivel");
        Meio(2.56f, "fita");
        Meio(0.96f, "folha", "pata");
        Meio(0.64f, "poeira", "coracao_mini", "estrela_mini");
        Pe(1.0f, "deco_flores", "deco_arbusto", "deco_arbusto_bosque", "deco_cogumelos");
        Pe(0.72f, "deco_novelos");
        Pe(1.3f, "deco_pirulito");
        Pe(1.15f, "deco_vaso");
        Pe(1.8f, "deco_antena");
        Pe(1.5f, "deco_planta");
        Pe(1.62f, "deco_bebedouro");

        // chãos: ponta de 0,5 + miolo de 3 x 3 que se repete + topo com a grama
        Fatia(4.65f, new Vector4(0.5f, 0.35f, 0.5f, 1.3f), true, "chao_campos", "chao_bosque", "chao_telhado", "chao_torre", "chao_escritorio", "nuvem");
        // plataformas finas
        var pontas = new Vector4(0.5f, 0f, 0.5f, 0f);
        Fatia(0.9f, pontas, true, "galho");
        Fatia(0.75f, pontas, true, "plat_telhado", "plat_torre", "esteira", "elevador", "prateleira");
        Fatia(0.75f, pontas, false, "varal", "nuvem_azul", "nuvem_cinza", "nuvem_fina", "marshmallow", "plat_escritorio");
        Fatia(0.45f, new Vector4(0.2f, 0f, 0.2f, 0f), false, "folha_voando");
        Fatia(2.5f, new Vector4(0.12f, 0.12f, 0.12f, 0.45f), false, "chamine");
        Fatia(2.6f, new Vector4(0.12f, 0.12f, 0.12f, 0.12f), false, "arquivo");
        return r;
    }

    /// <summary>Interface: bordas em pixels (ppu 100).</summary>
    static readonly Dictionary<string, Vector4> BordasUI = new Dictionary<string, Vector4>
    {
        { "ui_painel", new Vector4(56, 56, 56, 56) }, { "ui_botao", new Vector4(50, 50, 50, 50) }, { "ui_botao_foco", new Vector4(50, 50, 50, 50) },
        { "ui_balao", new Vector4(44, 44, 44, 44) }, { "ui_pilula", new Vector4(47, 40, 47, 40) }, { "ui_etiqueta", new Vector4(31, 28, 31, 28) },
        { "ui_barra", new Vector4(23, 20, 23, 20) }, { "ui_barra_borda", new Vector4(31, 28, 31, 28) },
    };

    /// <summary>Configura a importação de toda a arte pintada.</summary>
    public static void Importar()
    {
        var pastas = new[] { Pecas, Cenario, Camadas }.Select(p => p.TrimEnd('/')).Where(AssetDatabase.IsValidFolder).ToArray();
        var guids = AssetDatabase.FindAssets("t:Texture2D", pastas);
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            string nome = Path.GetFileNameWithoutExtension(path);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null || nome == "barao" || nome == "Fundo") continue; // o Barão e o fundo antigo não são desta arte
            EditorUtility.DisplayProgressBar("Arte pintada", "Importando " + nome, 0.3f * i / guids.Length);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.maxTextureSize = 2048;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.wrapMode = TextureWrapMode.Clamp;
            TamanhoDoPng(path, out int larg, out int alt);
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteBorder = Vector4.zero;
            s.spriteMeshType = SpriteMeshType.Tight;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.spritePixelsPerUnit = 100f;
            s.mipmapEnabled = false;

            if (path.StartsWith(Camadas))
            {
                bool camada = !nome.StartsWith("ceu_") && !nome.EndsWith("_raios");
                if (camada) s.spritePixelsPerUnit = larg / LarguraCamada;
                s.spriteMeshType = SpriteMeshType.FullRect;
            }
            else if (Regras.TryGetValue(nome, out var r))
            {
                float ppu = alt / r.altura;
                s.spritePixelsPerUnit = ppu;
                s.spriteAlignment = (int)SpriteAlignment.Custom;
                s.spritePivot = r.pivo;
                s.mipmapEnabled = true; // desenhos grandes mostrados pequenos: sem isso o pelo cintila
                if (r.fatias)
                {
                    s.spriteMeshType = SpriteMeshType.FullRect;
                    s.spriteBorder = r.borda * ppu;
                    s.mipmapEnabled = false;
                }
            }
            else if (BordasUI.TryGetValue(nome, out var b))
            {
                s.spriteMeshType = SpriteMeshType.FullRect;
                s.spriteBorder = b;
            }
            else if (nome.StartsWith("ui_") && nome != "ui_branco") s.mipmapEnabled = true;
            imp.SetTextureSettings(s);
            imp.SaveAndReimport();
        }
    }

    /// <summary>Largura e altura lidas do cabeçalho do PNG (o tamanho original, antes da importação).</summary>
    static void TamanhoDoPng(string path, out int larg, out int alt)
    {
        var b = new byte[24];
        using (var f = File.OpenRead(path)) f.Read(b, 0, 24);
        larg = (b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19];
        alt = (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23];
    }

    static Sprite S(string nome)
    {
        foreach (var pasta in new[] { Pecas, Camadas, Cenario })
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(pasta + nome + ".png");
            if (s != null) return s;
        }
        Debug.LogWarning("[ArtePintada] Sprite não encontrado: " + nome);
        return null;
    }

    // ------------------------------------------------------------------ prefabs

    static void EditarPrefab(string relativo, System.Action<GameObject> editar)
    {
        string caminho = GeradorPrefabs.Caminho(relativo);
        if (!File.Exists(caminho)) { Debug.LogWarning("[ArtePintada] Prefab não encontrado: " + caminho); return; }
        var raiz = PrefabUtility.LoadPrefabContents(caminho);
        try
        {
            editar(raiz);
            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }

    static AnimarSprite.Conjunto Conjunto(string parado, float fps, bool sempre, params string[] quadros) =>
        new AnimarSprite.Conjunto { parado = S(parado), quadros = quadros.Select(S).ToArray(), fps = fps, sempre = sempre };

    static void Animar(string prefab, params AnimarSprite.Conjunto[] conjuntos) => EditarPrefab(prefab, raiz =>
    {
        var a = raiz.GetComponent<AnimarSprite>();
        if (a == null) a = raiz.AddComponent<AnimarSprite>();
        a.conjuntos = conjuntos;
    });

    static void Inimigos()
    {
        Animar("Inimigos/Ratobo",
            Conjunto("ratobo", 9f, false, "ratobo_0", "ratobo_1", "ratobo_2", "ratobo_3"),
            Conjunto("ratobo_sem_capacete", 9f, false, "ratobo_sem_capacete_0", "ratobo_sem_capacete_1", "ratobo_sem_capacete_2", "ratobo_sem_capacete_3"));
        Animar("Inimigos/CaoGravata",
            Conjunto("cao", 8f, false, "cao_0", "cao_1", "cao_2", "cao_3"),
            Conjunto("cao_tonto", 5f, true, "cao_tonto_0", "cao_tonto_1"));
        Animar("Inimigos/CorvoClipe", Conjunto("corvo", 12f, false, "corvo_0", "corvo_1", "corvo_2", "corvo_1"));
        Animar("Inimigos/PomboCarimbo", Conjunto("pombo", 10f, true, "pombo_0", "pombo_1", "pombo_2", "pombo_1"));
    }

    static Image Placa(Transform pai, string nome, string sprite, Vector2 ancora, Vector2 pos, Vector2 tam, Vector2 pivo)
    {
        var t = pai.Find(nome);
        var go = t != null ? t.gameObject : UIK.Novo(nome, pai);
        UIK.Pos(go, ancora, pos, tam, pivo);
        var img = go.GetComponent<Image>();
        if (img == null) img = go.AddComponent<Image>();
        img.sprite = S(sprite);
        img.type = img.sprite != null && img.sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
        img.raycastTarget = false;
        return img;
    }

    static void Hud() => EditarPrefab("UI/HUD_Fase", raiz =>
    {
        var ui = raiz.GetComponent<UIFase>();
        var hud = raiz.transform.Find("HUD");
        var meio = new Vector2(0.5f, 0.5f);

        // vida: retrato da Kat + placa roxa com os corações
        var grupo = ui.coracoes[0].transform.parent;
        var placa = Placa(grupo, "Placa", "ui_pilula", UIK.TopoEsq, new Vector2(84f, -90f), new Vector2(ui.placaMargem + 5f * ui.placaPorCoracao, 92f), new Vector2(0f, 0.5f));
        placa.transform.SetAsFirstSibling();
        ui.placaCoracoes = placa.rectTransform;
        for (int i = 0; i < ui.coracoes.Length; i++)
            UIK.Pos(ui.coracoes[i].gameObject, UIK.TopoEsq, new Vector2(232f + i * ui.placaPorCoracao, -89f), new Vector2(76f, 76f));
        Placa(grupo, "Retrato da Kat", "retrato_kat", UIK.TopoEsq, new Vector2(106f, -94f), new Vector2(148f, 148f), meio).transform.SetAsLastSibling();

        // estrelas
        Placa(hud, "Placa das estrelas", "ui_pilula", UIK.Topo, new Vector2(20f, -75f), new Vector2(290f, 84f), meio).transform.SetAsFirstSibling();
        UIK.Pos(ui.iconeEstrela.gameObject, UIK.Topo, new Vector2(-105f, -73f), new Vector2(112f, 112f));
        UIK.Pos(ui.textoEstrelas.gameObject, UIK.Topo, new Vector2(95f, -75f), new Vector2(260f, 80f));

        // laços dourados
        Placa(ui.grupoLacos.transform, "Placa", "ui_pilula", UIK.TopoDir, new Vector2(-290f, -75f), new Vector2(290f, 84f), meio).transform.SetAsFirstSibling();

        // barra do chefe: cápsula com a vida recortada por dentro
        var barra = ui.barraChefe.transform;
        var borda = barra.Find("Borda");
        if (borda != null) { var b = borda.GetComponent<Image>(); b.sprite = S("ui_barra_borda"); b.type = Image.Type.Sliced; b.color = Color.white; b.rectTransform.sizeDelta = new Vector2(824f, 64f); }
        var fundo = barra.Find("Fundo");
        if (fundo != null)
        {
            var f = fundo.GetComponent<Image>();
            f.sprite = S("ui_barra"); f.type = Image.Type.Sliced; f.color = new Color(0.2f, 0.11f, 0.34f);
            if (fundo.GetComponent<Mask>() == null) fundo.gameObject.AddComponent<Mask>();
            ui.vidaChefe.transform.SetParent(fundo, false);
            UIK.Esticar(ui.vidaChefe.gameObject);
            ui.vidaChefe.color = new Color(1f, 0.31f, 0.56f);
        }
    });

    static readonly Color TextoRoxo = new Color(0.294f, 0.165f, 0.47f);

    static void TextoSemContorno(Text t)
    {
        t.color = TextoRoxo;
        foreach (var o in t.GetComponents<Outline>()) Object.DestroyImmediate(o);
    }

    static void Dialogos() => EditarPrefab("UI/CaixaDialogo", raiz =>
    {
        var cd = raiz.GetComponent<CaixaDialogo>();
        TextoSemContorno(cd.texto);
        TextoSemContorno(cd.dicaTexto);
        Etiqueta(cd.nome, cd.caixa.transform, new Vector2(245f, -2f), 34, 62f);
        Etiqueta(cd.dicaNome, cd.dica.transform, new Vector2(185f, -2f), 28, 52f);
        // caixa baixa, para não cobrir o chão nem a Kat
        UIK.Pos(cd.caixa, UIK.Baixo, new Vector2(0f, 121f), new Vector2(1500f, 210f));
        UIK.Pos(cd.moldura.gameObject, UIK.Esq, new Vector2(125f, 0f), new Vector2(180f, 180f));
        UIK.Pos(cd.retrato.gameObject, UIK.Centro, Vector2.zero, new Vector2(168f, 168f));
        UIK.Pos(cd.texto.gameObject, UIK.TopoEsq, new Vector2(250f + 580f, -118f), new Vector2(1160f, 140f));
        UIK.Pos(cd.dicaTexto.gameObject, UIK.TopoEsq, new Vector2(190f + 275f, -100f), new Vector2(550f, 130f));
    });

    /// <summary>Nome de quem fala dentro de uma etiqueta rosa que cresce com o texto.</summary>
    static void Etiqueta(Text nome, Transform painel, Vector2 pos, int tamanho, float altura)
    {
        var img = Placa(painel, "Etiqueta", "ui_etiqueta", UIK.TopoEsq, pos, new Vector2(260f, altura), new Vector2(0f, 0.5f));
        var h = img.GetComponent<HorizontalLayoutGroup>();
        if (h == null) h = img.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(28, 28, 4, 8);
        h.childAlignment = TextAnchor.MiddleCenter;
        h.childControlWidth = h.childControlHeight = true;
        h.childForceExpandWidth = h.childForceExpandHeight = false;
        var c = img.GetComponent<ContentSizeFitter>();
        if (c == null) c = img.gameObject.AddComponent<ContentSizeFitter>();
        c.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        nome.transform.SetParent(img.transform, false);
        nome.fontSize = tamanho;
        nome.color = Color.white;
        nome.alignment = TextAnchor.MiddleCenter;
        foreach (var o in nome.GetComponents<Outline>()) o.effectColor = new Color(0.7f, 0.16f, 0.42f);
    }

    // ------------------------------------------------------------------ fases

    static readonly string[] Tema = { "", "campos", "bosque", "nuvens", "telhados", "torre", "presidencia" };

    static void Registrar(Object o) { if (PrefabUtility.IsPartOfPrefabInstance(o)) PrefabUtility.RecordPrefabInstancePropertyModifications(o); }

    static IEnumerable<T> Todos<T>(Scene cena) where T : Component => cena.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true));

    static void CenaDaFase(int n)
    {
        string caminho = GeradorCenas.DirFases + Fluxo.Fases[n] + ".unity";
        if (!File.Exists(caminho)) { Debug.LogWarning("[ArtePintada] Cena não encontrada: " + caminho); return; }
        var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
        string tema = Tema[n];

        var solidos = Todos<Solido>(cena).ToList();
        foreach (var s in solidos) Vestir(s, tema);

        // nuvens de enfeite usavam o mesmo desenho do chão de nuvem
        var nuvem = S("nuvem_fundo");
        foreach (var sr in Todos<SpriteRenderer>(cena))
            if (sr.sprite != null && sr.sprite.name.StartsWith("nuvem") && sr.drawMode == SpriteDrawMode.Simple && sr.GetComponentInParent<Solido>() == null && sr.sprite != nuvem)
            { sr.sprite = nuvem; Registrar(sr); }

        var gerente = Todos<GerenteFase>(cena).FirstOrDefault();
        var cam = Todos<CameraKat>(cena).FirstOrDefault();
        Fundo(cena, tema, gerente, cam);
        Enfeites(cena, tema, n, solidos);

        foreach (var sr in Todos<SpriteRenderer>(cena))
        {
            // sombra do trecho escuro da fase 4 com borda suave (era um retângulo de borda dura)
            if (sr.name == "Trecho escuro") { sr.sprite = S("sombra_suave"); sr.transform.localScale = new Vector3(15f, 11f, 1f); sr.transform.position = new Vector3(sr.transform.position.x, 3f, 0f); Registrar(sr); }
            // novelo no meio do vidro, apoiado na base
            if (n == 6 && sr.name == "Novelo Arco-Íris") { var p = sr.transform.position; p.y = 4.3f; sr.transform.position = p; Registrar(sr.transform); }
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }

    /// <summary>Troca o desenho de um sólido pela versão pintada. A colisão não muda.</summary>
    static void Vestir(Solido s, string tema)
    {
        var v = s.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(x => x.drawMode != SpriteDrawMode.Simple);
        if (v == null || v.sprite == null) return;
        string atual = v.sprite.name;
        if (atual.EndsWith("_0")) atual = atual.Substring(0, atual.Length - 2);
        float alt = s.tamanho.y, larg = s.tamanho.x;
        string novo = atual;
        bool chao = atual.StartsWith("chao_") || atual == "nuvem";
        if (chao && alt <= 1.3f)
        {
            novo = atual == "nuvem" ? "nuvem_fina" : atual == "chao_campos" || atual == "chao_bosque" ? "galho" : atual.Replace("chao_", "plat_");
            chao = false;
        }
        else if (atual == "chao_telhado" && larg <= 1.6f) { novo = "chamine"; chao = false; }
        else if (atual == "folha") novo = "folha_voando";

        var sprite = S(novo);
        if (sprite == null) return;
        float h = sprite.bounds.size.y;
        v.sprite = sprite;
        if (chao)
        {
            // estreito e com o fundo fora da câmera: completa ladrilhos de 3 un. para baixo, sem emenda no topo
            float meio = alt + 0.35f - 1.8f, sobra = 0f;
            if (larg < 4f && meio > 0f && s.transform.position.y - alt * 0.5f < -3f) sobra = Mathf.Ceil(meio / 3f - 0.001f) * 3f - meio;
            s.folgaDesenho = new Vector2(0.35f, sobra);
            v.drawMode = SpriteDrawMode.Tiled;
            // largos: ladrilhos inteiros, sem emenda; estreitos: corta o que sobrar
            v.tileMode = larg >= 4f ? SpriteTileMode.Adaptive : SpriteTileMode.Continuous;
            v.adaptiveModeThreshold = 0.5f;
        }
        else if (novo == "chamine" || novo == "arquivo")
        {
            s.folgaDesenho = Vector2.zero;
            v.drawMode = SpriteDrawMode.Sliced;
        }
        else
        {
            float cima = novo == "galho" ? 0.35f : 0f;
            s.folgaDesenho = new Vector2(cima, h - cima - alt);
            bool repetir = Regras.TryGetValue(novo, out var r) && r.repetir;
            v.drawMode = repetir ? SpriteDrawMode.Tiled : SpriteDrawMode.Sliced;
            if (repetir)
            {
                v.tileMode = novo == "galho" ? SpriteTileMode.Continuous : SpriteTileMode.Adaptive;
                v.adaptiveModeThreshold = 0.5f;
            }
        }
        s.AjustarDesenho(v);
        Registrar(s);
        Registrar(v);
        Registrar(v.transform);
    }

    static Transform GrupoNovo(Scene cena, string nome)
    {
        foreach (var velho in cena.GetRootGameObjects().Where(g => g.name == nome).ToArray()) Object.DestroyImmediate(velho);
        var go = new GameObject(nome);
        SceneManager.MoveGameObjectToScene(go, cena);
        return go.transform;
    }

    static void Fundo(Scene cena, string tema, GerenteFase g, CameraKat cam)
    {
        if (cam != null && cam.fundo != null)
        {
            cam.fundo.sprite = S(tema == "presidencia" ? "fundo_presidencia" : "ceu_" + tema);
            var b = cam.fundo.sprite.bounds.size;
            float alt = cam.tamanho * 2f * 1.05f, larg = alt * 16f / 9f;
            float e = Mathf.Max(alt / b.y, larg / b.x);
            cam.fundo.transform.localScale = new Vector3(e, e, 1f);
            Registrar(cam.fundo);
            var velho = cam.transform.Find("Raios de sol");
            if (velho != null) Object.DestroyImmediate(velho.gameObject);
            if (tema == "bosque")
            {
                var raios = new GameObject("Raios de sol").AddComponent<SpriteRenderer>();
                raios.transform.SetParent(cam.transform, false);
                raios.transform.localPosition = new Vector3(0f, 0f, 19f);
                raios.transform.localScale = new Vector3(e, e, 1f);
                raios.sprite = S("bosque_raios");
                raios.sortingOrder = -70;
            }
        }
        var grupo = GrupoNovo(cena, GrupoFundo);
        if (tema == "presidencia" || g == null) return;
        if (tema == "torre")
        {
            // parede do escritório: repete para os lados e para cima
            var p = Camada(grupo, "Parede (repete para cima)", "torre_parede", -90, g.limites, 0f, 0.25f, 0f);
            float alturaParede = 11f * 5f;
            p.size = new Vector2(LarguraCamada * 2f, alturaParede);
            p.transform.position = new Vector3(g.limites.center.x, g.limites.yMin - 3f + alturaParede * 0.5f, 0f);
            return;
        }
        Camada(grupo, "Longe", tema + "_longe", -90, g.limites, 0.8f, 0.85f, 3f);
        Camada(grupo, "Perto", tema + "_perto", -80, g.limites, 0.5f, 0.6f, 3f);
    }

    /// <summary>
    /// Faixa que se repete na horizontal. A imagem mostra de 2,5 abaixo do chão até 8,5 acima (mais 3 de sobra embaixo);
    /// alinhada para a câmera na altura <paramref name="alturaCamera"/>.
    /// </summary>
    static SpriteRenderer Camada(Transform pai, string nome, string sprite, int ordem, Rect limites, float fator, float fatorY, float alturaCamera)
    {
        var sr = new GameObject(nome).AddComponent<SpriteRenderer>();
        sr.transform.SetParent(pai, false);
        sr.sprite = S(sprite);
        sr.sortingOrder = ordem;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        float h = sr.sprite.bounds.size.y;
        float larg = Mathf.Ceil((limites.width * (1f - fator) + 44f) / LarguraCamada) * LarguraCamada;
        sr.size = new Vector2(larg, h);
        float topo = 8.5f - alturaCamera * fatorY;
        sr.transform.position = new Vector3(limites.xMin * (1f - fator) - 22f + larg * 0.5f, topo - h * 0.5f, 0f);
        var px = sr.gameObject.AddComponent<Parallax>();
        px.fator = fator;
        px.fatorY = fatorY;
        return sr;
    }

    static string[] EnfeitesDoTema(string tema)
    {
        switch (tema)
        {
            case "campos": return new[] { "deco_flores", "deco_arbusto", "deco_flores" };
            case "bosque": return new[] { "deco_cogumelos", "deco_arbusto_bosque", "deco_novelos" };
            case "nuvens": return new[] { "deco_pirulito" };
            case "telhados": return new[] { "deco_vaso", "deco_antena" };
            case "torre": return new[] { "deco_planta", "deco_bebedouro" };
            default: return new string[0];
        }
    }

    /// <summary>Flores, arbustos, vasos... em cima dos chãos, longe de checkpoints, NPCs, itens e blocos.</summary>
    static void Enfeites(Scene cena, string tema, int n, List<Solido> solidos)
    {
        var grupo = GrupoNovo(cena, GrupoEnfeites);
        var lista = EnfeitesDoTema(tema);
        if (lista.Length == 0) return;
        var ocupados = new List<Vector2>();
        foreach (var c in Todos<Checkpoint>(cena)) ocupados.Add(c.transform.position);
        foreach (var c in Todos<Figurante>(cena)) ocupados.Add(c.transform.position);
        foreach (var c in Todos<Coletavel>(cena)) if (c.tipo == Coletavel.Tipo.Fita) ocupados.Add(c.transform.position);
        foreach (var c in Todos<SpriteRenderer>(cena)) if (c.sprite != null && c.sprite.name.StartsWith("placa")) ocupados.Add(c.transform.position);
        var rnd = new System.Random(500 + n);
        int k = 0;
        float passo = tema == "torre" ? 7f : 5f;
        foreach (var s in solidos.OrderBy(q => q.transform.position.x))
        {
            if (s.tamanho.x < 5f || s.tipo != Solido.Tipo.Solido || s.esteira != 0f || s.cai || s.elevador || s.mola > 0f || s.deslocamento != Vector2.zero) continue;
            var a = s.Area;
            for (float x = a.xMin + 1.2f + (float)rnd.NextDouble() * 2f; x < a.xMax - 1f; x += passo * (0.7f + (float)rnd.NextDouble() * 0.8f))
            {
                if (ocupados.Any(p => Mathf.Abs(p.x - x) < 1.4f && Mathf.Abs(p.y - a.yMax) < 3f)) continue;
                var area = new Rect(x - 0.9f, a.yMax + 0.05f, 1.8f, 1.4f);
                if (solidos.Any(o => o != s && o.Area.Overlaps(area))) continue;
                string nome = lista[k++ % lista.Length];
                var sr = new GameObject(nome).AddComponent<SpriteRenderer>();
                sr.transform.SetParent(grupo, false);
                sr.sprite = S(nome);
                sr.flipX = rnd.NextDouble() < 0.5;
                sr.sortingOrder = 0; // atrás da grama do chão (1) e dos personagens
                sr.transform.position = new Vector3(x, a.yMax - (tema == "torre" ? 0f : 0.06f), 0f);
                sr.transform.localScale = Vector3.one * (0.85f + (float)rnd.NextDouble() * 0.3f);
            }
        }
    }

    // ------------------------------------------------------------------ mapa

    static void Mapa()
    {
        string caminho = GeradorCenas.DirMenus + Fluxo.Mapa + ".unity";
        if (!File.Exists(caminho)) return;
        var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
        foreach (var img in Todos<Image>(cena).Where(i => i.name == "Ponto"))
        {
            img.sprite = S("ui_ponto");
            img.color = Color.white;
            img.rectTransform.sizeDelta = new Vector2(20f, 20f);
            Registrar(img);
        }
        // placa atrás do título, que se perdia sobre as árvores
        var titulo = Todos<Text>(cena).FirstOrDefault(t => t.name == "Titulo");
        if (titulo != null)
        {
            var placa = Placa(titulo.transform.parent, "Placa do titulo", "ui_pilula", UIK.Topo, new Vector2(0f, -65f), new Vector2(700f, 100f), new Vector2(0.5f, 0.5f));
            placa.raycastTarget = false;
            titulo.color = Color.white;
            titulo.fontSize = 60;
            int i = titulo.transform.GetSiblingIndex(), j = placa.transform.GetSiblingIndex();
            if (j > i) placa.transform.SetSiblingIndex(i);
            Registrar(titulo);
        }
        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }
}
