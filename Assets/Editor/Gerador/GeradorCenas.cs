using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using A = Arte;

/// <summary>
/// Gera as cenas do jogo em Assets/Scenes (menus, cenas em quadros e uma cena por fase), os prefabs em
/// Assets/Prefabs e a lista de cenas do Build. Rode uma vez; depois edite as cenas e prefabs no Unity.
/// Rodar de novo SOBRESCREVE as cenas e os prefabs gerados.
/// </summary>
public static class GeradorCenas
{
    public const string Dir = "Assets/Scenes/";
    public const string DirMenus = Dir + "Menus/", DirCutscenes = Dir + "Cutscenes/", DirFases = Dir + "Fases/";
    public static string CaminhoTitulo => DirMenus + Fluxo.Titulo + ".unity";

    [MenuItem("Kitty Kat/Gerar cenas e prefabs (sobrescreve)", priority = 1)]
    public static void GerarComPergunta()
    {
        if (!EditorUtility.DisplayDialog("Kitty Kat",
                "Isto recria TODAS as cenas de Assets/Scenes (menus, cenas e fases) e os prefabs de Assets/Prefabs.\n\n" +
                "Mudanças feitas à mão nesses arquivos serão perdidas. Continuar?", "Gerar", "Cancelar"))
            return;
        Gerar();
    }

    public static bool Gerar()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
        try
        {
            EditorUtility.DisplayProgressBar("Kitty Kat", "Luz 2D e cena antiga...", 0.05f);
            PrepararLuzELimparSampleScene();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            EditorUtility.DisplayProgressBar("Kitty Kat", "Prefabs...", 0.15f);
            GeradorPrefabs.CriarTodos();

            foreach (var p in new[] { "Assets/Scenes", "Assets/Scenes/Menus", "Assets/Scenes/Cutscenes", "Assets/Scenes/Fases" })
                GeradorPrefabs.Pasta(p);

            EditorUtility.DisplayProgressBar("Kitty Kat", "Título...", 0.25f); Titulo();
            EditorUtility.DisplayProgressBar("Kitty Kat", "Prólogo...", 0.3f); Quadrinhos(Fluxo.Prologo, Prologo(), Fluxo.Mapa, true);
            EditorUtility.DisplayProgressBar("Kitty Kat", "Mapa...", 0.35f); Mapa();
            for (int n = 1; n <= 6; n++)
            {
                EditorUtility.DisplayProgressBar("Kitty Kat", "Fase " + n + "...", 0.35f + n * 0.08f);
                Fase(n);
            }
            EditorUtility.DisplayProgressBar("Kitty Kat", "Epílogo e créditos...", 0.9f);
            Quadrinhos(Fluxo.Epilogo, Epilogo(), Fluxo.Creditos, false);
            Creditos();
            ListaDoBuild();
            AssetDatabase.SaveAssets();
            ArtePintada.AplicarEmTudo();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
        EditorSceneManager.OpenScene(CaminhoTitulo);
        Debug.Log("[KatSetup] Cenas geradas em Assets/Scenes (Menus, Cutscenes, Fases) e prefabs em Assets/Prefabs. " +
                  "Abra Menus/00_Titulo e aperte Play.");
        return true;
    }

    // ------------------------------------------------------------------ comum

    static GameObject luzPrefab;

    /// <summary>Guarda a Global Light 2D da SampleScene como prefab (sem ela os sprites ficam pretos no URP 2D)
    /// e tira da SampleScene o objeto "Jogo" do protótipo antigo.</summary>
    static void PrepararLuzELimparSampleScene()
    {
        GeradorPrefabs.Pasta("Assets/Prefabs/Sistema");
        const string luzPath = GeradorPrefabs.Dir + "Sistema/LuzGlobal2D.prefab";
        const string sample = "Assets/Scenes/SampleScene.unity";
        luzPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(luzPath);

        if (System.IO.File.Exists(sample))
        {
            var cena = EditorSceneManager.OpenScene(sample, OpenSceneMode.Single);
            if (luzPrefab == null)
            {
                var luz = cena.GetRootGameObjects().FirstOrDefault(g => g.GetComponents<Component>().Any(c => c != null && c.GetType().Name == "Light2D"));
                if (luz != null) luzPrefab = PrefabUtility.SaveAsPrefabAsset(luz, luzPath);
            }
            bool mudou = false;
            foreach (var g in cena.GetRootGameObjects())
            {
                if (g.name == "Jogo") { Object.DestroyImmediate(g); mudou = true; continue; }
                var ck = g.GetComponent<CameraKat>();
                if (ck != null) { Object.DestroyImmediate(ck); mudou = true; }
            }
            if (mudou) EditorSceneManager.SaveScene(cena);
        }

        if (luzPrefab == null)
        {
            // plano B: cria a luz global por reflexão (o tipo fica no pacote do URP)
            var tipo = TypeCache.GetTypesDerivedFrom<Behaviour>().FirstOrDefault(t => t.Name == "Light2D");
            if (tipo != null)
            {
                var go = new GameObject("Global Light 2D");
                var c = go.AddComponent(tipo);
                var so = new SerializedObject(c);
                var lt = so.FindProperty("m_LightType");
                if (lt != null) { lt.intValue = 4; so.ApplyModifiedPropertiesWithoutUndo(); } // 4 = Global
                luzPrefab = PrefabUtility.SaveAsPrefabAsset(go, luzPath);
                Object.DestroyImmediate(go);
            }
            else Debug.LogWarning("[Gerador] Light2D não encontrada: se os sprites aparecerem pretos, adicione uma Global Light 2D nas cenas de fase.");
        }
    }

    static Scene NovaCena() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

    static Camera NovaCamera(Color fundo, Vector3 pos)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = pos;
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = fundo;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;
        go.AddComponent<AudioListener>();
        return cam;
    }

    static void SomDaCena(Som.TipoMusica tipo, int fase = 1, float volume = 1f)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(GeradorPrefabs.Carregar("Sistema/Som"));
        var s = go.GetComponent<Som>();
        s.musicaDaCena = tipo;
        s.fase = fase;
        s.volume = volume;
    }

    static void Luz()
    {
        if (luzPrefab != null) PrefabUtility.InstantiatePrefab(luzPrefab);
    }

    static GameObject Instancia(string prefab, Transform pai)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(GeradorPrefabs.Carregar(prefab), pai);
        return go;
    }

    static void Salvar(Scene cena, string pasta, string nome)
    {
        EditorSceneManager.SaveScene(cena, pasta + nome + ".unity");
    }

    static Text Dica(Transform pai, string texto) =>
        UIK.Txt(pai, "Ajuda de controles", texto, 26, Color.white, UIK.BaixoDir, new Vector2(-560f, 35f), new Vector2(1080f, 40f), TextAnchor.MiddleRight, 3f);

    // ------------------------------------------------------------------ título

    static void Titulo()
    {
        var cena = NovaCena();
        NovaCamera(new Color(0.74f, 0.9f, 1f), new Vector3(0f, 0f, -10f));
        SomDaCena(Som.TipoMusica.Tema);
        UIK.SistemaDeEventos();
        var canvas = UIK.Canvas("UI Titulo");
        var t = canvas.transform;
        var menu = canvas.gameObject.AddComponent<MenuTitulo>();
        var a = UIK.Arte;

        UIK.Fundo(t, "Fundo", UIK.S("fundo_campos"));
        var logo = Instancia("UI/Logo", t);
        UIK.Pos(logo, UIK.Topo, new Vector2(0f, -230f), new Vector2(900f, 260f));

        var kat = UIK.Img(t, "Kat", UIK.Q(a.idle, 0), UIK.Baixo, new Vector2(-430f, 30f), new Vector2(560f, 560f));
        kat.rectTransform.pivot = new Vector2(0.5f, 0f);
        kat.rectTransform.anchoredPosition = new Vector2(-430f, 30f);
        var an = kat.gameObject.AddComponent<AnimarImagem>();
        an.quadros = a.idle; an.fps = 6f; an.quadrosExtra = a.amor; an.extraACada = 5f; an.extraDuracao = 1f;

        var grupo = UIK.Novo("Menu", t);
        UIK.Esticar(grupo);
        menu.menu = grupo;
        menu.botaoJogar = UIK.Botao(grupo.transform, "Botao Jogar", "JOGAR", UIK.Centro, new Vector2(330f, 20f), new Vector2(440f, 125f), 60);
        menu.botaoOpcoes = UIK.Botao(grupo.transform, "Botao Opcoes", "OPÇÕES", UIK.Centro, new Vector2(330f, -135f), new Vector2(440f, 125f));
        var sair = UIK.Botao(grupo.transform, "Botao Sair", "SAIR", UIK.Centro, new Vector2(330f, -290f), new Vector2(440f, 125f));
        UIK.AoClicar(menu.botaoJogar, menu.Jogar);
        UIK.AoClicar(menu.botaoOpcoes, menu.AbrirOpcoes);
        UIK.AoClicar(sair, menu.Sair);
        Dica(t, "Mouse, setas ou controle para escolher · Enter ou clique para confirmar");

        var op = Instancia("UI/PainelOpcoes", t);
        UIK.Esticar(op);
        menu.opcoes = op.GetComponent<PainelOpcoes>();
        UIK.Ligar(menu.opcoes.aoFechar, menu.OpcoesFechadas);
        op.SetActive(false);

        UIK.Esticar(Instancia("UI/CaixaDialogo", t));
        Salvar(cena, DirMenus, Fluxo.Titulo);
    }

    // ------------------------------------------------------------------ mapa

    static readonly Vector2[] PosMapa =
    {
        Vector2.zero, new Vector2(500, 340), new Vector2(780, 220), new Vector2(1140, 220), new Vector2(1420, 340),
        new Vector2(840, 700), new Vector2(1090, 620)
    };

    static Vector2 Ancora(Vector2 px) => new Vector2(px.x / 1920f, 1f - px.y / 1080f);

    static void Mapa()
    {
        var cena = NovaCena();
        NovaCamera(new Color(0.74f, 0.9f, 1f), new Vector3(0f, 0f, -10f));
        SomDaCena(Som.TipoMusica.Tema);
        UIK.SistemaDeEventos();
        var canvas = UIK.Canvas("UI Mapa");
        var t = canvas.transform;
        var mm = canvas.gameObject.AddComponent<MenuMapa>();
        var a = UIK.Arte;

        var fundo = UIK.Fundo(t, "Mapa de Catland (fundo)", UIK.S("fundo_mapa")).transform;
        UIK.Txt(t, "Titulo", "Mapa de Catland", 72, A.Rosa, UIK.Topo, new Vector2(0f, -65f), new Vector2(1200f, 100f));

        // caminho tracejado entre as fases
        var caminhos = new List<Transform>();
        var gc = UIK.Novo("Caminho", fundo);
        UIK.Esticar(gc);
        for (int i = 1; i < 6; i++)
        {
            var g = UIK.Novo("Caminho " + i + "-" + (i + 1), gc.transform);
            UIK.Esticar(g);
            for (int d = 1; d < 8; d++)
            {
                var p = Vector2.Lerp(PosMapa[i], PosMapa[i + 1], d / 8f);
                UIK.Img(g.transform, "Ponto", UIK.S("ui_branco"), Ancora(p), Vector2.zero, new Vector2(14f, 14f), false, A.Rosa);
            }
            caminhos.Add(g.transform);
        }
        mm.caminhos = caminhos.ToArray();

        mm.fases = new Button[6];
        mm.concluidas = new GameObject[6];
        for (int i = 1; i <= 6; i++)
        {
            var b = UIK.Novo("Fase " + i + (i == 6 ? " (Barão)" : " - " + Fluxo.NomesFases[i]), fundo);
            UIK.Pos(b, Ancora(PosMapa[i]), Vector2.zero, new Vector2(120f, 120f));
            var img = b.AddComponent<Image>();
            img.sprite = UIK.S("ui_retrato");
            img.preserveAspect = true;
            var btn = b.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.ColorTint;
            btn.colors = new ColorBlock
            {
                normalColor = Color.white, highlightedColor = new Color(1f, 0.85f, 0.95f), selectedColor = new Color(1f, 0.85f, 0.95f),
                pressedColor = new Color(1f, 0.7f, 0.85f), disabledColor = new Color(0.6f, 0.6f, 0.65f), colorMultiplier = 1f, fadeDuration = 0.1f
            };
            UIK.Txt(b.transform, "Numero", i == 6 ? "!" : i.ToString(), 62, A.Rosa, UIK.Centro, Vector2.zero, new Vector2(120f, 120f));
            var ok = UIK.Img(b.transform, "Concluida", UIK.S("ui_estrela"), UIK.TopoDir, new Vector2(-8f, -8f), new Vector2(54f, 54f));
            var orelhas = UIK.Novo("Orelhas", b.transform);
            UIK.Esticar(orelhas);
            UIK.Img(orelhas.transform, "Orelha esquerda", UIK.S("ui_orelha"), UIK.TopoEsq, new Vector2(30f, 10f), new Vector2(50f, 50f)).rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            UIK.Img(orelhas.transform, "Orelha direita", UIK.S("ui_orelha"), UIK.TopoDir, new Vector2(-30f, 10f), new Vector2(50f, 50f));
            orelhas.transform.SetAsFirstSibling();
            orelhas.SetActive(false);
            var bk = b.AddComponent<BotaoKat>();
            bk.orelhas = orelhas;
            bk.escalaFoco = 1.15f;
            UIK.AoClicar(btn, mm.EntrarNaFase, i);
            mm.fases[i - 1] = btn;
            mm.concluidas[i - 1] = ok.gameObject;
        }

        var kat = UIK.Img(fundo, "Kat no mapa", UIK.Q(a.andar, 0), Ancora(PosMapa[1]), Vector2.zero, new Vector2(170f, 170f));
        kat.rectTransform.pivot = new Vector2(0.5f, 0.1f);
        var an = kat.gameObject.AddComponent<AnimarImagem>();
        an.quadros = a.andar; an.fps = 10f;
        mm.kat = kat.rectTransform;

        // painel com nome e laços
        var p2 = UIK.Painel(t, "Painel da fase", UIK.Baixo, new Vector2(0f, 145f), new Vector2(860f, 210f)).transform;
        mm.nomeFase = UIK.Txt(p2, "NomeDaFase", "Fase 1 · Campos do Ronrom", 48, A.Rosa, UIK.Topo, new Vector2(0f, -55f), new Vector2(820f, 60f));
        var gl = UIK.Novo("LacosDourados", p2);
        UIK.Esticar(gl);
        mm.grupoLacos = gl;
        mm.lacos = new Image[3];
        for (int i = 0; i < 3; i++)
            mm.lacos[i] = UIK.Img(gl.transform, "Laco " + (i + 1), UIK.S("ui_laco_vazio"), UIK.Topo, new Vector2(-80f + i * 80f, -135f), new Vector2(64f, 64f));
        mm.lacoCheio = UIK.S("laco");
        mm.lacoVazio = UIK.S("ui_laco_vazio");
        mm.contagemLacos = UIK.Txt(gl.transform, "Contagem", "0/3", 40, A.Amarelo, UIK.Topo, new Vector2(250f, -135f), new Vector2(200f, 50f), TextAnchor.MiddleLeft);
        mm.textoChefe = UIK.Txt(p2, "TextoChefe", "A Sala da Presidência te espera...", 36, Color.white, UIK.Topo, new Vector2(0f, -135f), new Vector2(820f, 50f));

        mm.voltar = UIK.Botao(t, "Botao Titulo", "TÍTULO", UIK.TopoEsq, new Vector2(170f, -70f), new Vector2(280f, 100f), 44);
        UIK.AoClicar(mm.voltar, mm.VoltarAoTitulo);
        Dica(t, "Escolha a fase com o mouse, setas ou controle · Enter ou clique para entrar · Esc: título");
        UIK.Esticar(Instancia("UI/CaixaDialogo", t));
        Salvar(cena, DirMenus, Fluxo.Mapa);
    }

    // ------------------------------------------------------------------ créditos

    static readonly string[] LinhasCreditos =
    {
        "Kitty Kat e o Novelo Arco-Íris", "",
        "Roteiro e direção", "Igor Fernando", "",
        "Música-tema", "\"Guardiã de Catland\"", "(gerada no Suno)", "",
        "Personagens", "Kat · Vovó Bigodinha · Pipoca", "Sombrinha · Mestra Nanquim · Clã Nanquim", "Barão Gravatão (Tito)", "",
        "Fonte", "Fredoka (SIL Open Font License)", "",
        "Protótipo feito com Unity 6", "",
        "Obrigado por jogar!", "Soneca obrigatória às três horas. Zzz...",
    };

    static void Creditos()
    {
        var cena = NovaCena();
        NovaCamera(new Color(0.08f, 0.1f, 0.24f), new Vector3(0f, 0f, -10f));
        SomDaCena(Som.TipoMusica.Tema);
        UIK.SistemaDeEventos();
        var canvas = UIK.Canvas("UI Creditos");
        var t = canvas.transform;
        var tc = canvas.gameObject.AddComponent<TelaCreditos>();
        var a = UIK.Arte;
        UIK.Cor(t, "Fundo", new Color(0.08f, 0.1f, 0.24f));

        var rol = UIK.Novo("Linhas (sobem)", t);
        UIK.Pos(rol, new Vector2(0.62f, 0f), Vector2.zero, new Vector2(1100f, LinhasCreditos.Length * 70f), new Vector2(0.5f, 1f));
        for (int i = 0; i < LinhasCreditos.Length; i++)
        {
            string l = LinhasCreditos[i];
            if (l == "") continue;
            bool titulo = i + 1 < LinhasCreditos.Length && (i == 0 || LinhasCreditos[i - 1] == "");
            UIK.Txt(rol.transform, l, l, titulo ? 46 : 38, titulo ? A.Rosa : Color.white, UIK.Topo, new Vector2(0f, -35f - i * 70f), new Vector2(1100f, 70f));
        }
        tc.rolagem = (RectTransform)rol.transform;

        var kat = UIK.Img(t, "Kat dormindo", UIK.Q(a.queda, 5), new Vector2(0.18f, 0.15f), Vector2.zero, new Vector2(320f, 320f));
        kat.rectTransform.pivot = new Vector2(0.5f, 0f);
        kat.gameObject.AddComponent<AnimarImagem>().pulsar = 0.02f;
        var z = UIK.Img(t, "Zzz", null, new Vector2(0.18f, 0.5f), new Vector2(80f, 0f), new Vector2(10f, 10f));
        z.enabled = false;
        UIK.Txt(z.transform, "z", "z  z", 50, Color.white, UIK.Centro, Vector2.zero, new Vector2(200f, 60f), TextAnchor.MiddleCenter, 3f);
        z.gameObject.AddComponent<AnimarImagem>().flutuar = 20f;

        var kd = UIK.Painel(t, "Kat Dourada", UIK.Centro, Vector2.zero, new Vector2(900f, 240f));
        UIK.Txt(kd.transform, "Texto", "Kat Dourada desbloqueada!", 64, A.Amarelo, UIK.Centro, Vector2.zero, new Vector2(880f, 200f));
        tc.katDourada = kd.gameObject;
        kd.gameObject.SetActive(false);

        var b = UIK.Botao(t, "Botao VoltarAoMapa", "VOLTAR AO MAPA", UIK.BaixoDir, new Vector2(-260f, 90f), new Vector2(440f, 105f), 44);
        UIK.AoClicar(b, tc.VoltarAoMapa);
        Salvar(cena, DirMenus, Fluxo.Creditos);
    }

    // ------------------------------------------------------------------ cenas em quadros

    class Fig
    {
        public Sprite[] quadros; public float x, y, altura, fps = 6f; public bool espelhar, flutua; public Color cor = Color.white;
        public static Fig De(string s, float x, float y, float h, bool esp = false, Color? cor = null, bool flutua = false) =>
            new Fig { quadros = new[] { UIK.S(s) }, x = x, y = y, altura = h, espelhar = esp, cor = cor ?? Color.white, flutua = flutua };
        public static Fig Kat(Sprite[] q, float x, float y, float h, float fps = 6f) => new Fig { quadros = q, x = x, y = y, altura = h, fps = fps };
    }

    class Quadro
    {
        public string nome, fundo; public bool cinza, logo; public float duracao = 3f;
        public List<Fig> figuras = new List<Fig>(); public Fala[] falas;
    }

    static Fala F(string q, string t, string e = "") => new Fala(q, t, e);

    static List<Quadro> Prologo()
    {
        var a = UIK.Arte;
        return new List<Quadro>
        {
            new Quadro { nome = "Catland", fundo = "fundo_telhados", figuras = { Fig.De("novelo", 0.5f, 0.62f, 0.3f, false, null, true) },
                falas = new[] { F("Narradora", "Em Catland, toda cor nasce de um ronrom feliz."), F("Narradora", "E todo ronrom mora no Novelo Arco-Íris.") } },
            new Quadro { nome = "Os ninjas", fundo = "fundo_telhados",
                figuras = { Fig.De("ninja_olhos", 0.25f, 0.35f, 0.06f), Fig.De("ninja_olhos", 0.7f, 0.28f, 0.06f), Fig.De("ninja_vermelho", 0.45f, 0.62f, 0.22f), Fig.De("novelo", 0.58f, 0.5f, 0.12f) },
                falas = new[] { F("Narradora", "Mas numa noite de lua cheia...") } },
            new Quadro { nome = "O Barão", fundo = "fundo_presidencia",
                figuras = { Fig.De("barao", 0.36f, 0.62f, 0.5f), Fig.De("caixa_vidro", 0.66f, 0.62f, 0.25f), Fig.De("novelo", 0.66f, 0.56f, 0.13f) },
                falas = new[] { F("Barão Gravatão", "Excelente trabalho. Chega de sonecas improdutivas!", "sorrindo"), F("Barão Gravatão", "A partir de hoje, Catland é um escritório!", "dramático") } },
            new Quadro { nome = "Kat acorda", fundo = "fundo_campos", cinza = true, figuras = { Fig.Kat(a.idle, 0.5f, 0.72f, 0.36f) },
                falas = new[] { F("Kat", "Miau?! Cadê a cor do céu?", "assustada") } },
            new Quadro { nome = "Vovó Bigodinha", fundo = "fundo_campos", cinza = true, figuras = { Fig.Kat(a.idle, 0.36f, 0.72f, 0.36f), Fig.De("vovo", 0.66f, 0.72f, 0.3f, true) },
                falas = new[] { F("Vovó Bigodinha", "Kat! Roubaram o Novelo Arco-Íris!", "preocupada"), F("Vovó Bigodinha", "Sem ele, ninguém mais vai conseguir ronronar."),
                                F("Kat", "Então eu vou buscar de volta!", "determinada"), F("Vovó Bigodinha", "Seu laço tem um fio do Novelo. Ele vai te proteger.", "sorrindo"),
                                F("Kat", "Patinha mágica, ativar!", "pose") } },
            new Quadro { nome = "Logo", fundo = "fundo_campos", logo = true, duracao = 3.5f, figuras = { Fig.Kat(a.amor, 0.5f, 0.92f, 0.34f, 8f) } },
        };
    }

    static List<Quadro> Epilogo()
    {
        var a = UIK.Arte;
        return new List<Quadro>
        {
            new Quadro { nome = "O ronrom voltou", fundo = "fundo_campos",
                figuras = { Fig.De("novelo", 0.5f, 0.45f, 0.2f, false, null, true), Fig.Kat(a.amor, 0.35f, 0.8f, 0.34f, 8f), Fig.De("vovo", 0.68f, 0.8f, 0.28f, true) },
                falas = new[] { F("Vovó Bigodinha", "Você trouxe o ronrom de volta, Kat.", "orgulhosa") } },
            new Quadro { nome = "Clã Nanquim", fundo = "fundo_campos",
                figuras = { Fig.De("ninja_vergonha", 0.25f, 0.82f, 0.2f), Fig.De("ninja_vergonha", 0.4f, 0.84f, 0.2f, true), Fig.De("mestra", 0.58f, 0.82f, 0.26f), Fig.De("sombrinha", 0.76f, 0.84f, 0.22f, true) },
                falas = new[] { F("Sombrinha", "Melhor contrato... da vida...", "sonolenta") } },
            new Quadro { nome = "Tito", fundo = "fundo_torre", figuras = { Fig.De("barao", 0.5f, 0.82f, 0.45f, false, new Color(1f, 0.92f, 0.95f)) },
                falas = new[] { F("Tito", "Nova regra da empresa: soneca obrigatória às três horas!") } },
            new Quadro { nome = "Pipoca", fundo = "fundo_campos", figuras = { Fig.De("pipoca", 0.5f, 0.82f, 0.28f) },
                falas = new[] { F("Pipoca", "Meu laço! Valeu, Kat!", "feliz") } },
            new Quadro { nome = "Até a próxima", fundo = "fundo_mapa", figuras = { Fig.Kat(a.amor, 0.5f, 0.8f, 0.42f, 8f) },
                falas = new[] { F("Kat", "Até a próxima aventura! Miau!", "piscando") } },
        };
    }

    static void Quadrinhos(string nomeCena, List<Quadro> lista, string proxima, bool ehPrologo)
    {
        var cena = NovaCena();
        NovaCamera(Color.black, new Vector3(0f, 0f, -10f));
        SomDaCena(Som.TipoMusica.Tema);
        UIK.SistemaDeEventos();
        var canvas = UIK.Canvas("UI Cena");
        var t = canvas.transform;
        var cq = canvas.gameObject.AddComponent<CenaQuadros>();
        cq.proximaCena = proxima;
        cq.ehPrologo = ehPrologo;
        UIK.Cor(t, "Preto", Color.black);
        var raizQ = UIK.Novo("Quadros", t);
        UIK.Esticar(raizQ);

        var dados = new List<CenaQuadros.Quadro>();
        for (int i = 0; i < lista.Count; i++)
        {
            var q = lista[i];
            var go = UIK.Novo("Quadro " + (i + 1) + " - " + q.nome, raizQ.transform);
            UIK.Esticar(go);
            var grupo = go.AddComponent<CanvasGroup>();
            UIK.Fundo(go.transform, "Fundo", UIK.S(q.fundo));
            if (q.cinza) UIK.Cor(go.transform, "Sem cor (cinza)", new Color(0.5f, 0.5f, 0.55f, 0.45f));
            foreach (var f in q.figuras)
            {
                var s = f.quadros != null && f.quadros.Length > 0 ? f.quadros[0] : null;
                float h = f.altura * 1080f;
                float w = s != null ? h * s.rect.width / s.rect.height : h;
                var img = UIK.Img(go.transform, s != null ? s.name : "Figura", s, new Vector2(f.x, 1f - f.y), Vector2.zero, new Vector2(w, h), true, f.cor);
                img.rectTransform.pivot = new Vector2(0.5f, 0f);
                img.rectTransform.anchoredPosition = Vector2.zero;
                if (f.espelhar) img.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                if (f.quadros.Length > 1 || f.flutua)
                {
                    var an = img.gameObject.AddComponent<AnimarImagem>();
                    if (f.quadros.Length > 1) { an.quadros = f.quadros; an.fps = f.fps; }
                    if (f.flutua) an.flutuar = 12f;
                }
            }
            if (q.logo)
            {
                var logo = Instancia("UI/Logo", go.transform);
                UIK.Pos(logo, UIK.Topo, new Vector2(0f, -260f), new Vector2(900f, 260f));
                for (int k = 0; k < 10; k++)
                {
                    float ang = k / 10f * Mathf.PI * 2f;
                    var c = UIK.Img(go.transform, "Coracaozinho", UIK.S("coracao_mini"), UIK.Topo, new Vector2(Mathf.Cos(ang) * 560f, -300f + Mathf.Sin(ang) * 220f), new Vector2(60f, 60f));
                    var an = c.gameObject.AddComponent<AnimarImagem>();
                    an.flutuar = 18f; an.pulsar = 0.15f;
                }
            }
            dados.Add(new CenaQuadros.Quadro { nome = q.nome, objeto = grupo, falas = q.falas, duracao = q.duracao, fanfarra = q.logo });
        }
        cq.quadros = dados.ToArray();

        UIK.Esticar(Instancia("UI/CaixaDialogo", t));
        var pular = UIK.Botao(t, "Botao Pular", "Pular (Esc)", UIK.TopoDir, new Vector2(-180f, -65f), new Vector2(300f, 90f), 36);
        pular.navigation = new Navigation { mode = Navigation.Mode.None };
        pular.GetComponent<BotaoKat>().somAoFocar = false;
        UIK.AoClicar(pular, cq.Pular);
        Salvar(cena, DirCutscenes, nomeCena);
    }

    // ------------------------------------------------------------------ fases

    static void Fase(int n)
    {
        var cena = NovaCena();
        var c = new ConstrutorDeFase();
        PlantaDasFases.Construir(n, c);

        // ---- sistema (fica no topo da Hierarchy)
        var gerente = new GameObject("Gerente da Fase").AddComponent<GerenteFase>();
        var cam = NovaCamera(new Color(0.74f, 0.9f, 1f), new Vector3(c.inicioKat.x + 3f, c.inicioKat.y + 3f, -10f));
        var ck = cam.gameObject.AddComponent<CameraKat>();
        var fundo = GeradorPrefabs.SpriteObj("Fundo", c.fundo, 1f, -100, cam.transform);
        fundo.transform.localPosition = new Vector3(0f, 0f, 20f);
        ck.fundo = fundo;
        var b = fundo.sprite != null ? fundo.sprite.bounds.size : Vector3.one;
        float alt = ck.tamanho * 2f * 1.05f, larg = alt * 16f / 9f;
        float esc = Mathf.Max(alt / b.y, larg / b.x);
        fundo.transform.localScale = new Vector3(esc, esc, 1f);
        Luz();
        SomDaCena(Som.TipoMusica.DaFase, n);
        UIK.SistemaDeEventos();
        var hud = (GameObject)PrefabUtility.InstantiatePrefab(GeradorPrefabs.Carregar("UI/HUD_Fase"));
        var kat = (GameObject)PrefabUtility.InstantiatePrefab(GeradorPrefabs.Carregar("Personagens/Kat"));
        kat.transform.position = c.inicioKat;
        var kc = kat.GetComponent<KatController>();
        kc.textoNoPrimeiroPisao = c.textoNoPrimeiroPisao;

        gerente.numero = n;
        gerente.nome = Fluxo.NomesFases[n];
        gerente.limites = c.limites;
        gerente.alturaMorte = c.alturaMorte;
        gerente.vertical = c.vertical;
        gerente.kat = kc;
        gerente.cam = ck;
        gerente.ui = hud.GetComponent<UIFase>();
        gerente.aoComecar = c.aoComecar;

        // ordem na Hierarchy: sistema, Kat, depois o mundo
        int i = 0;
        foreach (var go in new[] { gerente.gameObject, cam.gameObject })
            go.transform.SetSiblingIndex(i++);

        Salvar(cena, DirFases, Fluxo.Fases[n]);
    }

    // ------------------------------------------------------------------ build

    static void ListaDoBuild()
    {
        var caminhos = new List<string> { DirMenus + Fluxo.Titulo, DirCutscenes + Fluxo.Prologo, DirMenus + Fluxo.Mapa };
        for (int n = 1; n <= 6; n++) caminhos.Add(DirFases + Fluxo.Fases[n]);
        caminhos.Add(DirCutscenes + Fluxo.Epilogo);
        caminhos.Add(DirMenus + Fluxo.Creditos);
        EditorBuildSettings.scenes = caminhos.Select(p => new EditorBuildSettingsScene(p + ".unity", true)).ToArray();
    }
}
