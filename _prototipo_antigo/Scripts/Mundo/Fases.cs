using UnityEngine;
using static Construtor;

/// <summary>
/// As 5 fases + a sala do chefe final, montadas por código a partir do roteiro (seções 5 e 6).
/// Para mudar uma fase, edite o método dela: cada linha é um pedaço do cenário.
/// Medidas: a Kat pula ~3,5 para cima e ~4,5 para o lado; buracos aqui têm no máximo 4.
/// </summary>
public static class Fases
{
    public static readonly string[] Nomes =
    {
        "", "Campos do Ronrom", "Bosque dos Novelos", "Nuvens de Algodão-Doce",
        "Telhados de Nanquim", "Torre Gravatão S.A.", "Sala da Presidência"
    };

    public static void Construir(int fase, Construtor c)
    {
        switch (fase)
        {
            case 1: Campos(c); break;
            case 2: Bosque(c); break;
            case 3: Nuvens(c); break;
            case 4: Telhados(c); break;
            case 5: Torre(c); break;
            default: Presidencia(c); break;
        }
    }

    static void NuvensAoFundo(Construtor c, float x0, float x1, Color cor)
    {
        for (float x = x0; x < x1; x += 9f)
            c.Deco("nuvem", x + Random.Range(-2f, 2f), Random.Range(6f, 9f), Random.Range(1.2f, 2f), 0.6f, -50, cor);
    }

    // ------------------------------------------------------------------ 1. Campos do Ronrom
    static void Campos(Construtor c)
    {
        c.chaoSprite = "chao_campos"; c.fundo = "fundo_campos";
        c.inicioKat = new Vector3(3f, 0f, 0f);
        c.limites = new Rect(0f, -6f, 194f, 30f);
        NuvensAoFundo(c, 0f, 200f, new Color(1f, 1f, 1f, 0.8f));

        c.Chao(-2f, 30f);
        c.Dica(4f, "Use as setas (ou A e D) para andar, minha querida.");
        c.Estrelas(7f, 0.8f, 5);
        c.Dica(21f, "Aperte PULAR (Espaço)! Segure para pular mais alto.");
        c.Arco(26f, 1f, 7f, 2.6f, 6);

        c.Chao(33f, 58f);
        c.Dica(36f, "Pule em cima dele! Grudinhos odeiam cócegas na cabeça.");
        c.Grudinho(46f, 0f, 38f, 52f);
        c.aoCriarKat.Add(k => k.AoPisar = () => Efeitos.Texto(k.transform.position + Vector3.up * 2.3f, "Boing!", Arte.Rosa, 52f, 1f));
        c.Bloco(52f, 54f, 1.5f, -1f);
        c.Estrelas(52.5f, 2.3f, 2);
        c.Mao(55f, 3f, 3f);

        c.Chao(61f, 80f);
        c.Mao(62f, 3f, 3f);
        c.Mao(66f, 5.8f, 3f);
        c.Laco(0, 67.5f, 7f);
        c.Estrelas(62.5f, 3.8f, 3);
        var pipoca = c.Npc("pipoca_triste", 74f, 0f, 1.2f, false, true);
        c.Conversa(71.5f, () => pipoca.GetComponent<SpriteRenderer>().sprite = Arte.S("pipoca"),
            F("Pipoca", "Meu laço sumiu! Tá tudo ficando cinza!", "chorando"),
            F("Kat", "Calma, Pipoca. Eu acho seu laço!", "carinhosa"),
            F("Pipoca", "Vi uns laços dourados voando pra floresta...", "esperançoso"),
            F("Vovó Bigodinha", "Dica: cada fase tem 3 Laços Dourados escondidos."));
        c.Grudinho(77f, 0f, 75f, 79.5f);

        c.Chao(80f, 92f, 2f);
        c.Grudinho(86f, 2f, 81f, 91f);
        c.Estrelas(82f, 3f, 4, 2f);

        c.Chao(92f, 112f);
        var est = c.Npc("gatinho", 99f, 0f, 1.3f, true);
        c.Checkpoint(95.5f, 0f, est);
        c.Mao(101f, 3.4f, 2.5f);
        c.Mao(104f, 6.6f, 2.5f);
        c.Laco(1, 105.3f, 7.8f);
        c.Deco("cogumelo", 105f, 0.9f, 1.8f, 0f, 9); // "flor" que esconde a subida

        c.Arco(110f, 1f, 6f, 2.4f, 5);
        c.Chao(115f, 135f);
        c.Grudinho(120f, 0f, 116f, 126f);
        c.Grudinho(130f, 0f, 127f, 134f);
        c.Coracao(125f, 1.2f);
        c.Chao(135f, 150f, 2.5f);
        c.Grudinho(143f, 2.5f, 136f, 149f);
        c.Estrelas(137f, 3.5f, 6, 2f);

        c.Mao(150.5f, 3.4f, 2.5f);
        c.Chao(154f, 196f);
        c.Grudinho(162f, 0f, 155f, 168f);
        c.Ratobo(175f, 0f, 169f, 181f);
        c.Estrelas(157f, 1f, 8, 1.5f);
        c.Laco(2, 183f, 1.2f);
        c.Deco("ninja_olhos", 190f, 4.5f, 0.5f, 0f, 2);
        c.Conversa(185f, null,
            F("Kat", "Quem tá aí?", "desconfiada"),
            F("Voz misteriosa", "...Nada. Só o vento. Vush."));
        c.Fita(190f, 0f);
    }

    // ------------------------------------------------------------------ 2. Bosque dos Novelos
    static void Bosque(Construtor c)
    {
        c.chaoSprite = "chao_bosque"; c.fundo = "fundo_bosque";
        c.inicioKat = new Vector3(3f, 0f, 0f);
        c.limites = new Rect(0f, -6f, 200f, 32f);
        c.aoComecar = () => Dialogo.Mostrar(null,
            F("Vovó Bigodinha", "Novelos-bloco fecham o caminho. Use o SOCO!"),
            F("Kat", "Seis golpes de patinha!", "pose"),
            F("Vovó Bigodinha", "Soco: J ou Z. Chute voador: K ou X. Três socos seguidos dão a patinha de energia!"));

        c.Chao(-2f, 40f);
        c.Estrelas(6f, 0.8f, 4);
        for (int i = 0; i < 4; i++) c.Quebra(14f, i, "novelo_bloco", false, i == 0 ? Coletavel.Tipo.Estrela : (Coletavel.Tipo?)null);
        c.Grudinho(23f, 0f, 17f, 30f);
        c.Dica(28f, "Esse tem capacete! Pisar não basta. Chute ele!");
        c.Ratobo(35f, 0f, 30f, 39f);

        c.Chao(43f, 70f);
        c.Cogumelo(48f, 0f);
        c.Mao(49.5f, 6f, 3f);
        c.Estrelas(50f, 7f, 3);
        c.Cogumelo(56f, 0f);
        c.Mao(55f, 7f, 3f);
        c.Cogumelo(56.5f, 7f);
        c.Laco(0, 56.5f, 13.5f);
        c.Mao(64.5f, 4.6f, 3f);
        c.Corvo(66f, 4.6f);

        c.Chao(70f, 100f);
        c.Npc("lenhador", 76f, 0f, 1.4f, false, true);
        c.Conversa(73.5f, null,
            F("Gato lenhador", "Um gato de terno passou aqui...", "cansado"),
            F("Gato lenhador", "Disse que agora árvore de novelo só dá papel."),
            F("Kat", "Papel?! Que sem graça!", "brava"));
        c.Ratobo(84f, 0f, 79f, 92f);
        c.Grudinho(93f, 0f, 90f, 97f);
        c.Quebra(98f, 0f); c.Quebra(98f, 1f, "novelo_bloco", false, Coletavel.Tipo.Coracao);
        c.Laco(1, 99.4f, 0.8f); // atrás da parede falsa de novelo

        c.Chao(100f, 112f);
        var est = c.Npc("gatinho", 109f, 0f, 1.3f, true);
        c.Checkpoint(105f, 0f, est, "Falta pouco, Kat!");
        c.Mao(113f, 1.5f, 3f);
        c.Mao(117f, 3f, 3f);
        c.Mao(121f, 1.5f, 3f);
        c.Arco(113.5f, 2.5f, 10f, 2f, 7);

        c.Chao(124f, 150f);
        c.Ratobo(132f, 0f, 126f, 148f);
        c.Mao(138.5f, 5.1f, 3f);
        c.Corvo(140f, 5.1f);
        c.Quebra(145f, 0f); c.Quebra(146f, 0f); c.Quebra(145.5f, 1f, "novelo_bloco", false, Coletavel.Tipo.Estrela);

        c.Chao(150f, 202f);
        c.Cogumelo(152f, 0f);
        c.Mao(153f, 7f, 3f);
        c.Laco(2, 154.5f, 8.3f);
        c.Ratobo(170f, 0f, 164f, 180f);
        c.Grudinho(176f, 0f, 172f, 182f);
        c.Estrelas(160f, 0.8f, 8, 1.5f);
        c.Deco("placa", 189f, 0f, 1.8f, 0f, 3);
        c.Conversa(187f, null,
            F("Placa", "\"AVISO: brincadeiras proibidas. Ass.: Gerência Gravatão S.A.\""),
            F("Kat", "Gerência? Hmpf. Vou ter uma reunião com esse Gravatão.", "franzindo"));
        c.Fita(195f, 0f);
    }

    // ------------------------------------------------------------------ 3. Nuvens de Algodão-Doce
    static void Nuvens(Construtor c)
    {
        c.chaoSprite = "nuvem"; c.fundo = "fundo_nuvens";
        c.inicioKat = new Vector3(2f, 0f, 0f);
        c.limites = new Rect(-1f, -6f, 199f, 30f);
        c.alturaMorte = -6f;
        c.aoComecar = () => Dialogo.Mostrar(null,
            F("Vovó Bigodinha", "As nuvens daqui de cima são macias, mas cuidado!"),
            F("Vovó Bigodinha", "As cinzentas desmancham. As rosadas fazem boing."));
        c.Deco("dirigivel", 60f, 9f, 2f, 0.7f, -40);
        c.Deco("dirigivel", 150f, 8f, 1.6f, 0.75f, -40);

        c.Plat(-1f, 0f, 8f, 0.8f);
        c.Estrelas(2f, 1f, 4);
        c.Plat(10f, 0.5f, 4f, 0.8f);
        c.Cai(c.Plat(17f, 1f, 3f, 0.8f, "nuvem_cinza"));
        c.Gatilho(17f, 19f, () => Efeitos.Texto(Jogo.I.Kat.transform.position + Vector3.up * 2.3f, "Ei, volta aqui, nuvem!", Arte.Rosa, 40f, 1.5f), 1f, 3f);
        c.Plat(23f, 1.5f, 4f, 0.8f);
        c.Movel(c.Plat(29f, 1.5f, 3f, 0.6f, "nuvem_azul"), new Vector2(6f, 0f), 5f);
        c.Estrelas(30f, 3f, 5, 1.5f);
        c.Plat(40f, 1.5f, 4f, 0.8f);
        c.Grudinho(42f, 1.5f, 40.5f, 43.5f);
        c.Mola(c.Plat(46f, 0f, 2.5f, 0.8f, "marshmallow"));
        c.Plat(50f, 6f, 4f, 0.7f);
        c.Laco(0, 52f, 7.2f);
        c.Plat(49f, 1f, 5f, 0.8f);
        c.Mao(56f, 2.5f, 3f, "nuvem_fina");
        c.Mao(56f, 5f, 3f, "nuvem_fina");
        c.Estrelas(56.5f, 6f, 3);
        c.Dica(55f, "Segure BAIXO e aperte PULAR para descer da nuvem fina.");
        c.Plat(61f, 1f, 4f, 0.8f);
        c.Checkpoint(62.5f, 1f);

        c.Movel(c.Plat(66f, 1f, 3f, 0.6f, "nuvem_azul"), new Vector2(0f, 3f), 4f);
        c.Pombo(72f, 7f, 66f, 82f);
        c.Plat(71f, 4f, 4f, 0.8f);
        c.Cai(c.Plat(77f, 4f, 2.5f, 0.6f, "nuvem_cinza"));
        c.Cai(c.Plat(81f, 4f, 2.5f, 0.6f, "nuvem_cinza"));
        c.Cai(c.Plat(85f, 4f, 2.5f, 0.6f, "nuvem_cinza"));
        c.Estrelas(77.5f, 5.3f, 9, 1f);
        c.Plat(89f, 3f, 5f, 0.8f);
        c.Grudinho(91.5f, 3f, 89.5f, 93.5f);
        c.Coracao(93f, 4.5f);
        c.Mola(c.Plat(96f, 1f, 2.5f, 0.8f, "marshmallow"));
        c.Plat(99f, 6.5f, 4f, 0.7f);
        c.Laco(1, 101f, 7.7f);
        c.Plat(100f, 2f, 4f, 0.8f);
        c.Movel(c.Plat(106f, 2f, 3f, 0.6f, "nuvem_azul"), new Vector2(7f, 0f), 5f);

        c.Plat(117f, 2f, 6f, 0.8f);
        c.Checkpoint(118f, 2f, null, "Você está indo muito bem!");
        var holo = c.Deco("barao", 125f, 4f, 3.2f, 0f, 2, new Color(0.6f, 0.9f, 1f, 0f));
        c.Gatilho(119f, 121f, () =>
        {
            holo.color = new Color(0.6f, 0.9f, 1f, 0.75f);
            Som.Tocar("ei", 0.6f);
            Dialogo.Mostrar(() => { holo.color = new Color(0.6f, 0.9f, 1f, 0f); Efeitos.Fumaca(holo.transform.position + Vector3.up * 1.5f); },
                F("Barão Gravatão", "Senhorita Kat. Você não tem hora marcada.", "irritado"),
                F("Kat", "Devolve o Novelo, Barão!", "desafiadora"),
                F("Barão Gravatão", "Impossível. Está arquivado.", "ajeitando a gravata"),
                F("Barão Gravatão", "Clã Nanquim! Cuidem da visitante."),
                F("Kat", "Clã... Nanquim?", "pensativa"));
        });

        c.Plat(125f, 2f, 3f, 0.8f);
        c.Pombo(132f, 7f, 124f, 142f);
        c.Cai(c.Plat(130f, 3f, 2.5f, 0.6f, "nuvem_cinza"));
        c.Plat(134f, 3.5f, 3f, 0.8f);
        c.Mola(c.Plat(139f, 1.5f, 2.5f, 0.8f, "marshmallow"));
        c.Plat(143f, 5f, 4f, 0.8f);
        c.Estrelas(143.5f, 6f, 4);
        c.Movel(c.Plat(149f, 5f, 3f, 0.6f, "nuvem_azul"), new Vector2(0f, -3f), 4f);
        c.Plat(154f, 2f, 5f, 0.8f);
        c.Grudinho(156.5f, 2f, 154.5f, 158.5f);
        c.Plat(161f, 3f, 3f, 0.8f);
        c.Pombo(168f, 7.5f, 160f, 176f);
        c.Cai(c.Plat(166f, 3.5f, 2.5f, 0.6f, "nuvem_cinza"));
        c.Cai(c.Plat(170f, 4f, 2.5f, 0.6f, "nuvem_cinza"));
        c.Plat(174f, 4f, 5f, 0.8f);
        c.Mao(175.5f, 7.3f, 3f, "nuvem_fina");
        c.Laco(2, 177f, 8.4f);
        c.Plat(181f, 3f, 4f, 0.8f);
        c.Plat(187f, 3f, 11f, 0.8f);
        c.Estrelas(188f, 4f, 4);
        c.Fita(195f, 3f);
    }

    // ------------------------------------------------------------------ 4. Telhados de Nanquim + Mestra Nanquim
    static void Telhados(Construtor c)
    {
        c.chaoSprite = "chao_telhado"; c.fundo = "fundo_telhados";
        c.inicioKat = new Vector3(3f, 0f, 0f);
        c.limites = new Rect(0f, -6f, 162f, 30f);
        c.aoComecar = () => Dialogo.Mostrar(null,
            F("Vovó Bigodinha", "Ninjas Nanquim são rápidos. Observe antes de pular.", "sussurrando"),
            F("Vovó Bigodinha", "Quando o olho amarelo piscar, eles vão atacar!"));

        c.Chao(-2f, 20f);
        c.Estrelas(5f, 0.8f, 4);
        c.Bloco(14f, 15.5f, 2.5f, 0f);
        c.Conversa(10f, null,
            F("Ninja", "Ninguém passa pelos telhados. Ordens do chefe.", "sério"),
            F("Kat", "Nem se eu pedir por favorzinho?", "fofa"),
            F("Ninja", "...Não. Hã. Não!", "confuso"));
        c.NinjaShuriken(14.75f, 2.5f);

        c.Chao(23f, 40f, 1f);
        c.Bloco(33f, 34.5f, 3.5f, 1f);
        c.NinjaShuriken(33.75f, 3.5f);
        c.Movel(c.Mao(41f, 3f, 3f, "varal"), new Vector2(0f, 0.4f), 2f);
        c.Laco(0, 42.5f, 5.6f);
        c.Chao(46f, 62f, 1f);
        c.NinjaKunai(56f, 1f, 47f, 61f);
        c.Estrelas(48f, 2f, 5, 1.5f);

        c.Cai(c.Plat(63f, 2f, 2.2f, 0.5f));
        c.Cai(c.Plat(67f, 2.5f, 2.2f, 0.5f));
        c.Cai(c.Plat(71f, 2f, 2.2f, 0.5f));
        c.Chao(75f, 96f);
        var est = c.Npc("gatinho", 80f, 0f, 1.3f, true);
        c.Checkpoint(77f, 0f, est);
        // trecho escuro: só os olhos aparecem
        c.Deco("ui_branco", 90f, -1f, 8f, 0f, 15, new Color(0.05f, 0.05f, 0.15f, 0.45f)).transform.localScale = new Vector3(12f, 8f, 1f) / Arte.S("ui_branco").bounds.size.x;
        c.Deco("coracao_mini", 86f, 3f, 0.5f, 0f, 16, new Color(1f, 0.6f, 0.3f));
        c.NinjaSombra(92f, 0f, new Vector3(101f, 2f, 0f));
        c.Laco(1, 92f, 3.6f);

        c.Chao(98f, 108f, 2f);
        var sombrinha = c.Npc("sombrinha", 108.6f, 0.2f, 1.3f, false, true);
        sombrinha.pulinho = false;
        sombrinha.transform.rotation = Quaternion.Euler(0f, 0f, 160f);
        c.Conversa(106f, () =>
        {
            sombrinha.transform.rotation = Quaternion.identity;
            sombrinha.transform.position = new Vector3(106.8f, 2f, 0f);
            Dialogo.Mostrar(() =>
            {
                Efeitos.Fumaca(sombrinha.transform.position + Vector3.up);
                sombrinha.gameObject.SetActive(false);
            },
                F("Sombrinha", "...Obrigada.", "envergonhada"),
                F("Sombrinha", "O Barão prometeu uma casa quentinha pro clã."),
                F("Sombrinha", "Mas até agora só deu formulário.", "triste"),
                F("Kat", "Lá em casa tem almofada sobrando.", "sorrindo"),
                F("Sombrinha", "...Almofada? De verdade?", "olhos brilhando"),
                F("Sombrinha", "A Mestra Nanquim tá no telhado mais alto. Vai lá!", "decidida"));
        },
            F("Sombrinha", "Não me ajuda! Eu sou sua inimiga!", "assustada"),
            F("Kat", "Você tá pendurada. Inimiga depois, tá?", "carinhosa"));

        c.Chao(111f, 130f, 1f);
        c.Bloco(118f, 119.5f, 3.5f, 1f);
        c.NinjaShuriken(118.75f, 3.5f);
        c.Laco(2, 118.75f, 6.2f);
        c.NinjaKunai(126f, 1f, 120f, 129f);
        c.Mao(122.5f, 5.5f, 3f, "varal");
        c.Corvo(124f, 5.5f);
        c.Chao(130f, 162f, 1f);
        c.Checkpoint(133f, 1f, null, "Ela está logo ali. Coragem!");
        c.Coracao(136f, 2.2f);

        // Arena: telhado plano com um sino e duas chaminés
        c.Bloco(143.5f, 145f, 3.5f, 1f);
        c.Bloco(157f, 158.5f, 3.5f, 1f);
        c.Deco("sino", 151f, 6.5f, 1.8f, 0f, -5);
        var go = c.Objeto("Mestra Nanquim", new Vector3(156f, 1f, 0f));
        var mestra = go.AddComponent<ChefeMestraNanquim>();
        mestra.xMin = 141f; mestra.xMax = 161f; mestra.chaoY = 1f;
        mestra.chamines = new[] { new Vector3(144.25f, 3.5f, 0f), new Vector3(157.75f, 3.5f, 0f) };
        mestra.aoVencer = () => Dialogo.Mostrar(() =>
        {
            Jogo.I.TerminarChefe();
            c.Fita(151f, 1f);
        },
            F("Mestra Nanquim", "Sua pata é leve, mas seu coração é forte.", "ofegante"),
            F("Sombrinha", "Mestra, o Barão nunca vai pagar a gente!", "entrando"),
            F("Mestra Nanquim", "...Então o contrato está cancelado.", "pensativa"),
            F("Mestra Nanquim", "A torre do Barão fica onde era a Árvore do Ronrom."),
            F("Mestra Nanquim", "Vá. O clã vai pensar no que fazer."));
        c.Gatilho(143f, 146f, () =>
        {
            Jogo.I.TravarArena(141f, 161f, new Vector3(151f, 5.5f, -10f));
            Dialogo.Mostrar(() => Jogo.I.ComecarChefe(mestra),
                F("Mestra Nanquim", "Você chegou longe, gatinha de laço.", "calma"),
                F("Kat", "Por que você ajuda o Barão?"),
                F("Mestra Nanquim", "Um ninja cumpre o contrato. Prepare-se."));
        });
    }

    // ------------------------------------------------------------------ 5. Torre Gravatão S.A. (vertical)
    static void Torre(Construtor c)
    {
        c.chaoSprite = "chao_torre"; c.fundo = "fundo_torre";
        c.inicioKat = new Vector3(3f, 0f, 0f);
        c.limites = new Rect(0f, -3f, 20f, 42f);
        c.alturaMorte = -6f;
        c.vertical = true;

        c.Bloco(-1f, 0f, 40f, -6f);
        c.Bloco(20f, 21f, 40f, -6f);
        // andar 0: recepção
        c.Chao(0f, 20f, 0f);
        c.Npc("robo", 9f, 0f, 1.6f);
        c.Conversa(7f, null,
            F("Recepção-Robô", "Bem-vinda à Gravatão S.A. Seu crachá, por favor."),
            F("Kat", "Meu crachá é essa patinha aqui.", "mostrando a pata"),
            F("Recepção-Robô", "Crachá... inválido. Segurança!"));
        c.Cao(15f, 0f, 11f, 18.5f);
        c.Plat(16.5f, 2f, 3f, 0.5f);

        // andar 4 (passagem à direita)
        c.Bloco(0f, 6f, 4f, 3.4f);
        c.Esteira(c.Bloco(6f, 11f, 4f, 3.4f, "esteira"), -2.5f);
        c.Bloco(11f, 15f, 4f, 3.4f);
        c.Grudinho(8f, 4f, 1f, 14f, true);
        c.Estrelas(2f, 5f, 4, 1.5f);
        c.Plat(0.5f, 6f, 3f, 0.5f);

        // andar 8 (passagem à esquerda)
        c.Bloco(5f, 20f, 8f, 7.4f);
        c.Quebra(9f, 8f, "pastas", true); c.Quebra(9f, 9f, "pastas", true, Coletavel.Tipo.Coracao);
        c.Laco(0, 9f, 10.6f);
        c.Pombo(12f, 11.2f, 6f, 19f);
        c.Movel(c.Mao(15.5f, 10.2f, 2.4f, "folha"), new Vector2(3.5f, 0f), 2.2f).emLoop = true;

        // andar 12 (passagem à direita) + elevador à esquerda
        c.Bloco(0f, 15f, 12f, 11.4f);
        c.Ratobo(8f, 12f, 5f, 14f);
        c.Elevador(c.Plat(0.5f, 12.6f, 3.5f, 0.4f, "elevador"), 4.2f);
        c.Laco(1, 2.2f, 18.4f);
        c.Dica(3f, "Fique em cima do elevador para subir!");

        // andar 16 (passagem à esquerda): Sombrinha + checkpoint
        c.Bloco(5f, 20f, 16f, 15.4f);
        c.Checkpoint(12f, 16f, null, "Falta pouco!");
        var sombrinha = c.Npc("sombrinha", 16f, 16f, 1.3f, false, true);
        c.Conversa(14.5f, () => { Efeitos.Fumaca(sombrinha.transform.position + Vector3.up); sombrinha.gameObject.SetActive(false); },
            F("Sombrinha", "Desliguei as câmeras. De nada!", "piscando"),
            F("Sombrinha", "O Barão tá no último andar. Sala da Presidência."),
            F("Kat", "Valeu, Sombrinha!", "feliz"),
            F("Sombrinha", "Eu seguro os guardas. Vai!"));
        c.Cao(8f, 16f, 6f, 11f);
        c.Plat(16.5f, 18f, 3f, 0.5f);

        // andar 20
        c.Bloco(0f, 15f, 20f, 19.4f);
        c.Grudinho(6f, 20f, 1f, 14f, true);
        c.Pombo(8f, 23.2f, 2f, 18f);
        c.Estrelas(3f, 21f, 6, 1.5f);
        c.Cai(c.Plat(0.5f, 22f, 3f, 0.5f));

        // andar 24
        c.Bloco(5f, 11f, 24f, 23.4f);
        c.Esteira(c.Bloco(11f, 20f, 24f, 23.4f, "esteira"), 2.5f);
        c.Ratobo(8f, 24f, 5.5f, 10.5f);
        c.Plat(16.5f, 26f, 3f, 0.5f);

        // andar 28
        c.Bloco(0f, 15f, 28f, 27.4f);
        c.Cao(7f, 28f, 1f, 14f);
        c.Laco(2, 18f, 30.5f);
        c.Plat(0.5f, 30f, 3f, 0.5f);

        // andar 32: porta da Presidência
        c.Bloco(5f, 20f, 32f, 31.4f);
        c.Deco("placa", 14f, 32f, 1.8f, 0f, 3);
        c.Gatilho(12.5f, 13.5f, () => Efeitos.Texto(new Vector3(14f, 35f, 0f), "NÃO PERTURBE: REUNIÃO ETERNA", Arte.Vermelho, 36f, 3f), 31f, 36f);
        c.Conversa(15.5f, null, F("Kat", "Patinha mágica... ativar!", "respirando fundo"));
        c.Fita(18f, 32f);
    }

    // ------------------------------------------------------------------ 6. Chefe final: Barão Gravatão
    static void Presidencia(Construtor c)
    {
        c.chaoSprite = "chao_escritorio"; c.fundo = "fundo_presidencia";
        c.inicioKat = new Vector3(2.5f, 0f, 0f);
        c.limites = new Rect(0f, -3f, 20f, 14f);
        c.Bloco(-1f, 0f, 14f, -6f);
        c.Bloco(20f, 21f, 14f, -6f);
        c.Chao(0f, 20f, 0f);
        c.Mao(7.5f, 2.4f, 5f, "chao_escritorio");
        c.Bloco(0.2f, 1.7f, 2.6f, 0f, "arquivo");
        c.Bloco(18.3f, 19.8f, 2.6f, 0f, "arquivo");
        var caixa = c.Deco("caixa_vidro", 10f, 4.2f, 2f, 0f, -6);
        var novelo = c.Deco("novelo", 10f, 4.8f, 1.1f, 0f, -7);

        var go = c.Objeto("Barão Gravatão", new Vector3(16f, 0f, 0f));
        var barao = go.AddComponent<ChefeBarao>();
        barao.xMin = 1f; barao.xMax = 19f; barao.chaoY = 0f;
        barao.topoDaMesa = new Vector3(10f, 2.4f, 0f);

        c.aoComecar = () =>
        {
            Jogo.I.TravarArena(0.4f, 19.6f, new Vector3(10f, 4.5f, -10f));
            Dialogo.Mostrar(() => Jogo.I.ComecarChefe(barao),
                F("Barão Gravatão", "Você está atrasada para a reunião.", "de costas"),
                F("Barão Gravatão", "Pauta de hoje: o fim das sonecas."),
                F("Kat", "O Novelo não é seu! Ele é de todo mundo!", "brava"),
                F("Barão Gravatão", "Brincar não paga as contas, mocinha!", "bravo"),
                F("Kat", "Mas faz a gente feliz!", "determinada"),
                F("Barão Gravatão", "Reunião... INICIADA!", "gravata se mexendo"));
        };

        barao.aoVencer = () =>
        {
            Jogo.I.TerminarChefe();
            caixa.color = new Color(1f, 1f, 1f, 0.3f);
            novelo.transform.position = barao.transform.position + Vector3.up * 3.4f;
            Efeitos.Coracoes(novelo.transform.position, 10);
            Dialogo.Mostrar(() =>
            {
                barao.StartCoroutine(barao.VirarTito());
                Dialogo.Mostrar(() => Jogo.I.FimDoJogo(),
                    F("Barão Gravatão", "...Prrr. Prrrrr.", "baixinho"),
                    F("Barão Gravatão", "Eu... ronronei. Faz tanto tempo.", "emocionado"),
                    F("Kat", "Quer brincar com a gente?", "carinhosa"),
                    F("Tito", "Meu nome é Tito. Eu... acho que quero.", "tímido"));
            },
                F("Barão Gravatão", "Que... que cócega é essa...", "nariz coçando"),
                F("Barão Gravatão", "Atchim!"));
        };
    }
}
