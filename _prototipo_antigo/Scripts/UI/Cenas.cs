using System;
using System.Collections.Generic;
using UnityEngine;
using static Construtor;

/// <summary>Um personagem desenhado numa cena (posição em fração da tela, pés na base).</summary>
public class Figura
{
    public Func<Sprite[]> quadros;
    public float x, y, altura, fps = 6f;
    public bool espelhar;
    public Color cor = Color.white;
    public bool flutua;

    public static Figura De(string sprite, float x, float y, float altura, bool espelhar = false, Color? cor = null, bool flutua = false) =>
        new Figura { quadros = () => new[] { Arte.S(sprite) }, x = x, y = y, altura = altura, espelhar = espelhar, cor = cor ?? Color.white, flutua = flutua };

    public static Figura Kat(Func<Sprite[]> quadros, float x, float y, float altura, float fps = 6f, bool espelhar = false) =>
        new Figura { quadros = quadros, x = x, y = y, altura = altura, fps = fps, espelhar = espelhar };
}

/// <summary>Um quadro de cena: fundo, personagens e falas (ou um título que fica alguns segundos).</summary>
public class Quadro
{
    public string fundo;
    public Color corFundo = Color.white;
    public List<Figura> figuras = new List<Figura>();
    public Fala[] falas;
    public bool logo;
    public float duracao = 3f;
}

/// <summary>Prólogo e epílogo do roteiro (seções 5.0 e 5.7).</summary>
public static class Cenas
{
    static KatArt A => Arte.Dados;

    public static List<Quadro> Prologo()
    {
        var cinza = new Color(0.75f, 0.75f, 0.8f);
        return new List<Quadro>
        {
            new Quadro { fundo = "fundo_telhados",
                figuras = { Figura.De("novelo", 0.5f, 0.62f, 0.3f, false, null, true) },
                falas = new[] { F("Narradora", "Em Catland, toda cor nasce de um ronrom feliz."),
                                F("Narradora", "E todo ronrom mora no Novelo Arco-Íris.") } },
            new Quadro { fundo = "fundo_telhados",
                figuras = { Figura.De("ninja_olhos", 0.25f, 0.35f, 0.06f), Figura.De("ninja_olhos", 0.7f, 0.28f, 0.06f),
                            Figura.De("ninja_vermelho", 0.45f, 0.62f, 0.22f), Figura.De("novelo", 0.58f, 0.5f, 0.12f) },
                falas = new[] { F("Narradora", "Mas numa noite de lua cheia...") } },
            new Quadro { fundo = "fundo_presidencia",
                figuras = { Figura.De("barao", 0.36f, 0.62f, 0.5f), Figura.De("caixa_vidro", 0.66f, 0.62f, 0.25f),
                            Figura.De("novelo", 0.66f, 0.56f, 0.13f) },
                falas = new[] { F("Barão Gravatão", "Excelente trabalho. Chega de sonecas improdutivas!", "sorrindo"),
                                F("Barão Gravatão", "A partir de hoje, Catland é um escritório!", "dramático") } },
            new Quadro { fundo = "fundo_campos", corFundo = cinza,
                figuras = { Figura.Kat(() => A.idle, 0.5f, 0.72f, 0.36f) },
                falas = new[] { F("Kat", "Miau?! Cadê a cor do céu?", "assustada") } },
            new Quadro { fundo = "fundo_campos", corFundo = cinza,
                figuras = { Figura.Kat(() => A.idle, 0.36f, 0.72f, 0.36f), Figura.De("vovo", 0.66f, 0.72f, 0.3f, true) },
                falas = new[] { F("Vovó Bigodinha", "Kat! Roubaram o Novelo Arco-Íris!", "preocupada"),
                                F("Vovó Bigodinha", "Sem ele, ninguém mais vai conseguir ronronar."),
                                F("Kat", "Então eu vou buscar de volta!", "determinada"),
                                F("Vovó Bigodinha", "Seu laço tem um fio do Novelo. Ele vai te proteger.", "sorrindo"),
                                F("Kat", "Patinha mágica, ativar!", "pose") } },
            new Quadro { fundo = "fundo_campos", logo = true, duracao = 3.5f,
                figuras = { Figura.Kat(() => A.amor, 0.5f, 0.92f, 0.34f, 8f) } },
        };
    }

    public static List<Quadro> Epilogo()
    {
        return new List<Quadro>
        {
            new Quadro { fundo = "fundo_campos",
                figuras = { Figura.De("novelo", 0.5f, 0.45f, 0.2f, false, null, true), Figura.Kat(() => A.amor, 0.35f, 0.8f, 0.34f, 8f),
                            Figura.De("vovo", 0.68f, 0.8f, 0.28f, true) },
                falas = new[] { F("Vovó Bigodinha", "Você trouxe o ronrom de volta, Kat.", "orgulhosa") } },
            new Quadro { fundo = "fundo_campos",
                figuras = { Figura.De("ninja_vergonha", 0.25f, 0.82f, 0.2f), Figura.De("ninja_vergonha", 0.4f, 0.84f, 0.2f, true),
                            Figura.De("mestra", 0.58f, 0.82f, 0.26f), Figura.De("sombrinha", 0.76f, 0.84f, 0.22f, true) },
                falas = new[] { F("Sombrinha", "Melhor contrato... da vida...", "sonolenta") } },
            new Quadro { fundo = "fundo_torre",
                figuras = { Figura.De("barao", 0.5f, 0.82f, 0.45f, false, new Color(1f, 0.92f, 0.95f)) },
                falas = new[] { F("Tito", "Nova regra da empresa: soneca obrigatória às três horas!") } },
            new Quadro { fundo = "fundo_campos",
                figuras = { Figura.De("pipoca", 0.5f, 0.82f, 0.28f) },
                falas = new[] { F("Pipoca", "Meu laço! Valeu, Kat!", "feliz") } },
            new Quadro { fundo = "fundo_mapa",
                figuras = { Figura.Kat(() => A.amor, 0.5f, 0.8f, 0.42f, 8f) },
                falas = new[] { F("Kat", "Até a próxima aventura! Miau!", "piscando") } },
        };
    }

    public static readonly string[] Creditos =
    {
        "Kitty Kat e o Novelo Arco-Íris", "",
        "Roteiro e direção", "Igor Fernando", "",
        "Música-tema", "\"Guardiã de Catland\"", "(gerada no Suno)", "",
        "Personagens", "Kat · Vovó Bigodinha · Pipoca", "Sombrinha · Mestra Nanquim · Clã Nanquim", "Barão Gravatão (Tito)", "",
        "Fonte", "Fredoka (SIL Open Font License)", "",
        "Protótipo feito com Unity 6", "",
        "Obrigado por jogar!", "Soneca obrigatória às três horas. Zzz...",
    };
}
