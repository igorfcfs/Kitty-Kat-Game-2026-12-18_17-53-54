using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using A = Arte;

/// <summary>Prefabs da interface: caixa de diálogo, painel de opções, logo e o HUD completo da fase.</summary>
public static class GeradorUIPrefabs
{
    public static void CriarTodos()
    {
        CaixaDialogo();
        PainelOpcoes();
        Logo();
        HudFase();
    }

    static GameObject Raiz(string nome)
    {
        var go = UIK.Novo(nome, null);
        UIK.Esticar(go);
        ((RectTransform)go.transform).sizeDelta = Vector2.zero;
        return go;
    }

    // ------------------------------------------------------------------ diálogo

    static void CaixaDialogo()
    {
        var raiz = Raiz("CaixaDialogo");
        var cd = raiz.AddComponent<CaixaDialogo>();

        // conversa: painel creme embaixo, retrato à esquerda
        var caixa = UIK.Painel(raiz.transform, "Caixa", UIK.Baixo, new Vector2(0f, 170f), new Vector2(1500f, 280f));
        var btn = caixa.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        UIK.AoClicar(btn, cd.Avancar);
        var moldura = UIK.Img(caixa.transform, "Moldura", UIK.S("ui_retrato"), UIK.Esq, new Vector2(145f, 0f), new Vector2(230f, 230f));
        var ret = UIK.Img(moldura.transform, "Retrato", null, UIK.Centro, Vector2.zero, new Vector2(215f, 215f));
        var nome = UIK.Txt(caixa.transform, "Nome", "Kat", 34, A.Rosa, UIK.TopoEsq, new Vector2(290f + 560f, -45f), new Vector2(1120f, 50f), TextAnchor.UpperLeft, 3f);
        var texto = UIK.Txt(caixa.transform, "Texto", "Fala...", 44, Color.white, UIK.TopoEsq, new Vector2(290f + 565f, -165f), new Vector2(1130f, 180f), TextAnchor.UpperLeft, 4f, true);
        var pata = UIK.Img(caixa.transform, "Pata", UIK.S("pata"), UIK.BaixoDir, new Vector2(-62f, 62f), new Vector2(56f, 56f));
        cd.caixa = caixa.gameObject;
        cd.moldura = moldura.rectTransform;
        cd.retrato = ret;
        cd.nome = nome;
        cd.texto = texto;
        cd.pata = pata.gameObject;
        caixa.gameObject.SetActive(false);

        // dica da Vovó: canto inferior direito
        var dica = UIK.Painel(raiz.transform, "Dica", UIK.BaixoDir, new Vector2(-420f, 135f), new Vector2(760f, 190f));
        dica.raycastTarget = false;
        var grupo = dica.gameObject.AddComponent<CanvasGroup>();
        grupo.blocksRaycasts = false;
        var dm = UIK.Img(dica.transform, "Moldura", UIK.S("ui_retrato"), UIK.Esq, new Vector2(95f, 0f), new Vector2(150f, 150f));
        var dr = UIK.Img(dm.transform, "Retrato", UIK.S("vovo"), UIK.Centro, Vector2.zero, new Vector2(140f, 140f));
        var dn = UIK.Txt(dica.transform, "Nome", "Vovó Bigodinha", 30, A.Rosa, UIK.TopoEsq, new Vector2(190f + 275f, -38f), new Vector2(550f, 40f), TextAnchor.UpperLeft, 3f);
        var dt = UIK.Txt(dica.transform, "Texto", "Dica...", 34, Color.white, UIK.TopoEsq, new Vector2(190f + 275f, -115f), new Vector2(550f, 110f), TextAnchor.UpperLeft, 3f, true);
        cd.dica = grupo;
        cd.dicaRetrato = dr;
        cd.dicaNome = dn;
        cd.dicaTexto = dt;
        dica.gameObject.SetActive(false);

        GeradorPrefabs.Salvar(raiz, "UI/CaixaDialogo");
    }

    // ------------------------------------------------------------------ opções

    static void PainelOpcoes()
    {
        var raiz = Raiz("PainelOpcoes");
        UIK.Cor(raiz.transform, "Escurecer", new Color(0.1f, 0.05f, 0.15f, 0.55f), true);
        var p = UIK.Painel(raiz.transform, "Painel", UIK.Centro, Vector2.zero, new Vector2(1040f, 900f));
        var po = raiz.AddComponent<PainelOpcoes>();
        var t = p.transform;
        UIK.Txt(t, "Titulo", "Opções", 72, A.Rosa, UIK.Topo, new Vector2(0f, -80f), new Vector2(900f, 90f));

        float y0 = -190f, dy = 100f;
        string[] nomes = { "Música", "Efeitos", "Modo Ajudinha", "Tremor de tela" };
        for (int i = 0; i < nomes.Length; i++)
            UIK.Txt(t, "Rotulo " + nomes[i], nomes[i], 44, Color.white, UIK.TopoEsq, new Vector2(330f, y0 - i * dy), new Vector2(480f, 70f), TextAnchor.MiddleLeft);

        po.musica = UIK.Deslizante(t, "Musica", UIK.TopoEsq, new Vector2(780f, y0), new Vector2(380f, 34f));
        po.efeitos = UIK.Deslizante(t, "Efeitos", UIK.TopoEsq, new Vector2(780f, y0 - dy), new Vector2(380f, 34f));
        po.ajudinha = UIK.Caixinha(t, "ModoAjudinha", UIK.TopoEsq, new Vector2(640f, y0 - 2 * dy), 70f);
        po.textoAjudinha = UIK.Txt(t, "Valor Ajudinha", "Não", 38, A.Amarelo, UIK.TopoEsq, new Vector2(840f, y0 - 2 * dy), new Vector2(300f, 60f), TextAnchor.MiddleLeft);
        po.tremor = UIK.Caixinha(t, "TremorDeTela", UIK.TopoEsq, new Vector2(640f, y0 - 3 * dy), 70f);
        po.textoTremor = UIK.Txt(t, "Valor Tremor", "Ligado", 38, A.Amarelo, UIK.TopoEsq, new Vector2(840f, y0 - 3 * dy), new Vector2(300f, 60f), TextAnchor.MiddleLeft);

        po.verPrologo = UIK.Botao(t, "Botao VerPrologo", "Ver o prólogo", UIK.Topo, new Vector2(-240f, -640f), new Vector2(420f, 100f), 40);
        po.apagar = UIK.Botao(t, "Botao ApagarProgresso", "Apagar progresso", UIK.Topo, new Vector2(240f, -640f), new Vector2(420f, 100f), 40);
        po.voltar = UIK.Botao(t, "Botao Voltar", "Voltar", UIK.Topo, new Vector2(0f, -780f), new Vector2(420f, 100f), 44);
        UIK.AoClicar(po.verPrologo, po.VerPrologo);
        UIK.AoClicar(po.apagar, po.ApagarProgresso);
        UIK.AoClicar(po.voltar, po.Fechar);
        UIK.Txt(t, "Ajuda", "Esc volta", 26, Color.white, UIK.Baixo, new Vector2(0f, 30f), new Vector2(600f, 40f), TextAnchor.MiddleCenter, 3f);

        raiz.SetActive(false);
        GeradorPrefabs.Salvar(raiz, "UI/PainelOpcoes");
    }

    // ------------------------------------------------------------------ logo

    static void Logo()
    {
        var raiz = UIK.Novo("Logo", null);
        UIK.Pos(raiz, UIK.Centro, Vector2.zero, new Vector2(900f, 260f));
        UIK.Txt(raiz.transform, "Texto", "Kitty Kat", 190, A.Rosa, UIK.Centro, Vector2.zero, new Vector2(900f, 240f), TextAnchor.MiddleCenter, 7f);
        var laco = UIK.Img(raiz.transform, "Laco", UIK.S("laco"), UIK.Centro, new Vector2(-235f, 110f), new Vector2(90f, 90f), true, new Color(1f, 0.55f, 0.8f));
        laco.gameObject.AddComponent<AnimarImagem>().pulsar = 0.06f;
        var nov = UIK.Img(raiz.transform, "Novelo", UIK.S("novelo"), UIK.Centro, new Vector2(430f, -40f), new Vector2(130f, 130f));
        nov.gameObject.AddComponent<AnimarImagem>().girar = -40f;
        UIK.Txt(raiz.transform, "Subtitulo", "e o Novelo Arco-Íris", 54, Color.white, UIK.Centro, new Vector2(0f, -150f), new Vector2(900f, 70f));
        GeradorPrefabs.Salvar(raiz, "UI/Logo");
    }

    // ------------------------------------------------------------------ HUD da fase

    static void HudFase()
    {
        var canvas = UIK.Canvas("HUD_Fase");
        var raiz = canvas.gameObject;
        var ui = raiz.AddComponent<UIFase>();
        var a = UIK.Arte;

        // ---- HUD
        var hud = UIK.Novo("HUD", raiz.transform);
        UIK.Esticar(hud);
        var cor = UIK.Novo("Coracoes", hud.transform);
        UIK.Esticar(cor);
        ui.coracoes = new Image[5];
        for (int i = 0; i < 5; i++)
            ui.coracoes[i] = UIK.Img(cor.transform, "Coracao " + (i + 1), UIK.S("ui_coracao"), UIK.TopoEsq, new Vector2(80f + i * 100f, -75f), new Vector2(96f, 96f));
        ui.coracaoCheio = UIK.S("ui_coracao");
        ui.coracaoVazio = UIK.S("ui_coracao_vazio");

        ui.iconeEstrela = UIK.Img(hud.transform, "Estrela", UIK.S("ui_estrela"), UIK.Topo, new Vector2(-90f, -75f), new Vector2(90f, 90f));
        ui.textoEstrelas = UIK.Txt(hud.transform, "Contador de estrelas", "x 000", 56, Color.white, UIK.Topo, new Vector2(90f, -75f), new Vector2(260f, 80f), TextAnchor.MiddleLeft);

        var gl = UIK.Novo("LacosDourados", hud.transform);
        UIK.Esticar(gl);
        ui.grupoLacos = gl;
        ui.lacos = new Image[3];
        for (int i = 0; i < 3; i++)
            ui.lacos[i] = UIK.Img(gl.transform, "Laco " + (i + 1), UIK.S("ui_laco_vazio"), UIK.TopoDir, new Vector2(-380f + i * 90f, -75f), new Vector2(80f, 80f));
        ui.lacoCheio = UIK.S("laco");
        ui.lacoVazio = UIK.S("ui_laco_vazio");

        var bp = UIK.Botao(hud.transform, "Botao Pausa", "II", UIK.TopoDir, new Vector2(-75f, -75f), new Vector2(100f, 100f), 46);
        bp.navigation = new Navigation { mode = Navigation.Mode.None };
        UIK.AoClicar(bp, ui.BotaoPausa);

        // barra do chefe
        var barra = UIK.Novo("BarraDoChefe", hud.transform);
        UIK.Pos(barra, UIK.Topo, new Vector2(0f, -190f), new Vector2(812f, 56f));
        UIK.Img(barra.transform, "Borda", UIK.S("ui_branco"), UIK.Centro, Vector2.zero, new Vector2(812f, 56f), false, A.Ameixa);
        UIK.Img(barra.transform, "Fundo", UIK.S("ui_branco"), UIK.Centro, Vector2.zero, new Vector2(800f, 44f), false, new Color(0.9f, 0.85f, 0.9f));
        var vida = UIK.Img(barra.transform, "Vida", UIK.S("ui_branco"), UIK.Centro, Vector2.zero, new Vector2(800f, 44f), false, A.Vermelho);
        vida.type = Image.Type.Filled;
        vida.fillMethod = Image.FillMethod.Horizontal;
        vida.fillOrigin = 0;
        ui.vidaChefe = vida;
        ui.nomeChefe = UIK.Txt(barra.transform, "Nome", "Chefe", 38, Color.white, UIK.Centro, new Vector2(0f, 56f), new Vector2(800f, 50f));
        ui.barraChefe = barra;
        barra.SetActive(false);

        ui.tituloFase = UIK.Txt(hud.transform, "NomeDaFase", "Fase 1 · Campos do Ronrom", 76, A.Amarelo, UIK.Topo, new Vector2(0f, -320f), new Vector2(1800f, 120f), TextAnchor.MiddleCenter, 5f);

        var tf = UIK.Novo("TextosFlutuantes", hud.transform);
        UIK.Esticar(tf);
        tf.AddComponent<TextosFlutuantes>().fonte = UIK.Fonte;

        // ---- diálogo (prefab aninhado)
        var caixa = (GameObject)PrefabUtility.InstantiatePrefab(GeradorPrefabs.Carregar("UI/CaixaDialogo"), raiz.transform);
        UIK.Esticar(caixa);

        // ---- pausa
        var pausa = UIK.Cor(raiz.transform, "PainelPausa", new Color(0.1f, 0.05f, 0.15f, 0.55f), true).gameObject;
        UIK.Txt(pausa.transform, "Titulo", "Pausa", 90, A.Rosa, UIK.Topo, new Vector2(0f, -200f), new Vector2(800f, 120f));
        UIK.Img(pausa.transform, "Kat dormindo", UIK.Q(a != null ? a.queda : null, 5), UIK.Centro, new Vector2(-560f, -120f), new Vector2(300f, 300f))
            .gameObject.AddComponent<AnimarImagem>().pulsar = 0.02f;
        UIK.Txt(pausa.transform, "Zzz", "Zzz...", 44, Color.white, UIK.Centro, new Vector2(-560f, 80f), new Vector2(300f, 60f));
        ui.botaoContinuar = UIK.Botao(pausa.transform, "Botao Continuar", "CONTINUAR", UIK.Centro, new Vector2(0f, 120f), new Vector2(520f, 120f));
        ui.botaoOpcoes = UIK.Botao(pausa.transform, "Botao Opcoes", "OPÇÕES", UIK.Centro, new Vector2(0f, -40f), new Vector2(520f, 120f));
        var bm = UIK.Botao(pausa.transform, "Botao VoltarAoMapa", "VOLTAR AO MAPA", UIK.Centro, new Vector2(0f, -200f), new Vector2(520f, 120f), 46);
        UIK.AoClicar(ui.botaoContinuar, ui.BotaoContinuar);
        UIK.AoClicar(ui.botaoOpcoes, ui.BotaoOpcoes);
        UIK.AoClicar(bm, ui.BotaoVoltarAoMapa);
        ui.painelPausa = pausa;
        pausa.SetActive(false);

        var op = (GameObject)PrefabUtility.InstantiatePrefab(GeradorPrefabs.Carregar("UI/PainelOpcoes"), raiz.transform);
        UIK.Esticar(op);
        ui.opcoes = op.GetComponent<PainelOpcoes>();
        UIK.Ligar(ui.opcoes.aoFechar, ui.OpcoesFechadas);
        op.SetActive(false);

        // ---- soneca
        var son = UIK.Cor(raiz.transform, "PainelSoneca", new Color(0.08f, 0.1f, 0.24f), true).gameObject;
        var rnd = new System.Random(7);
        var ceu = UIK.Novo("Estrelinhas", son.transform);
        UIK.Esticar(ceu);
        for (int i = 0; i < 40; i++)
        {
            float x = (float)rnd.NextDouble(), y = (float)rnd.NextDouble() * 0.7f, s = 10f + (float)rnd.NextDouble() * 16f;
            var e = UIK.Img(ceu.transform, "Estrelinha", UIK.S("estrela_mini"), new Vector2(x, 1f - y), Vector2.zero, new Vector2(s * 2f, s * 2f), true, new Color(1f, 1f, 1f, 0.8f));
            var an = e.gameObject.AddComponent<AnimarImagem>();
            an.pulsar = 0.2f; an.velocidadePulsar = 3f;
        }
        var katDorme = UIK.Img(son.transform, "Kat dormindo", UIK.Q(a != null ? a.queda : null, 5), UIK.Baixo, new Vector2(0f, 240f), new Vector2(360f, 360f));
        katDorme.gameObject.AddComponent<AnimarImagem>().pulsar = 0.03f;
        var z = UIK.Img(son.transform, "Zzz", UIK.S("estrela_mini"), UIK.Baixo, new Vector2(170f, 520f), new Vector2(1f, 1f));
        z.enabled = false;
        UIK.Txt(z.transform, "Z", "Z z z", 60, Color.white, UIK.Centro, Vector2.zero, new Vector2(300f, 80f), TextAnchor.MiddleCenter, 3f);
        z.gameObject.AddComponent<AnimarImagem>().flutuar = 25f;
        UIK.Txt(son.transform, "Titulo", "Soneca!", 130, A.Amarelo, UIK.Topo, new Vector2(0f, -200f), new Vector2(1200f, 160f), TextAnchor.MiddleCenter, 6f);
        UIK.Txt(son.transform, "Subtitulo", "Kat já descansou. Vamos de novo?", 52, Color.white, UIK.Topo, new Vector2(0f, -320f), new Vector2(1600f, 80f));
        ui.painelSoneca = son;
        son.SetActive(false);

        // ---- resultado
        var res = UIK.Cor(raiz.transform, "PainelResultado", new Color(0.1f, 0.05f, 0.15f, 0.45f), true).gameObject;
        var pr = UIK.Painel(res.transform, "Painel", UIK.Centro, new Vector2(0f, 0f), new Vector2(1120f, 860f)).transform;
        ui.resultadoTitulo = UIK.Txt(pr, "Titulo", "Fase completa!", 80, A.Rosa, UIK.Topo, new Vector2(0f, -90f), new Vector2(1000f, 100f));
        ui.resultadoNome = UIK.Txt(pr, "NomeDaFase", "Campos do Ronrom", 44, Color.white, UIK.Topo, new Vector2(0f, -170f), new Vector2(1000f, 60f));
        UIK.Img(pr, "Estrela", UIK.S("ui_estrela"), UIK.TopoEsq, new Vector2(300f, -290f), new Vector2(110f, 110f));
        ui.resultadoEstrelas = UIK.Txt(pr, "Estrelas", "x 000", 56, A.Amarelo, UIK.TopoEsq, new Vector2(380f + 320f, -290f), new Vector2(640f, 80f), TextAnchor.MiddleLeft);
        ui.resultadoLacos = new Image[3];
        for (int i = 0; i < 3; i++)
            ui.resultadoLacos[i] = UIK.Img(pr, "Laco " + (i + 1), UIK.S("ui_laco_vazio"), UIK.TopoEsq, new Vector2(300f + i * 130f, -440f), new Vector2(100f, 100f));
        ui.resultadoContagem = UIK.Txt(pr, "ContagemLacos", "0/3", 50, A.Amarelo, UIK.TopoEsq, new Vector2(700f + 150f, -440f), new Vector2(300f, 70f), TextAnchor.MiddleLeft);

        var car = UIK.Novo("Carimbo FofuraAprovada", pr);
        UIK.Pos(car, UIK.Topo, new Vector2(0f, -600f), new Vector2(736f, 156f));
        car.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
        car.AddComponent<CanvasGroup>();
        UIK.Img(car.transform, "Borda", UIK.S("ui_branco"), UIK.Centro, Vector2.zero, new Vector2(736f, 156f), false, A.Menta);
        UIK.Img(car.transform, "Fundo", UIK.S("ui_branco"), UIK.Centro, Vector2.zero, new Vector2(720f, 140f), false, A.Creme);
        UIK.Txt(car.transform, "Texto", "FOFURA APROVADA!", 64, new Color(0.2f, 0.7f, 0.5f), UIK.Centro, Vector2.zero, new Vector2(720f, 140f), TextAnchor.MiddleCenter, 3f);
        ui.carimbo = (RectTransform)car.transform;

        ui.botaoResultado = UIK.Botao(pr, "Botao Continuar", "CONTINUAR", UIK.Baixo, new Vector2(0f, 90f), new Vector2(460f, 110f), 48);
        UIK.AoClicar(ui.botaoResultado, ui.BotaoProximo);
        ui.avisoContinuar = UIK.Txt(pr, "Aviso", "Aperte PULAR ou clique para continuar", 30, Color.white, UIK.Baixo, new Vector2(0f, 175f), new Vector2(1000f, 50f), TextAnchor.MiddleCenter, 3f).gameObject;
        ui.painelResultado = res;
        res.SetActive(false);

        GeradorPrefabs.Salvar(raiz, "UI/HUD_Fase");
    }
}
