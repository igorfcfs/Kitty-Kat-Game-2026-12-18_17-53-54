using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Uma fala: quem fala, a expressão do retrato e o texto (máx. ~12 palavras, roteiro 5).</summary>
[Serializable]
public class Fala
{
    public string quem;
    public string expressao;
    public string texto;
    public Fala(string quem, string texto, string expressao = "") { this.quem = quem; this.texto = texto; this.expressao = expressao; }
}

/// <summary>
/// Lógica das conversas (roteiro 10.4): texto letra por letra (30 letras/s) com o "som de fala" de cada
/// personagem; pular mostra tudo, pular de novo avança. Também as dicas da Vovó (somem em 4 s, sem pausar).
/// Quem desenha é o <see cref="CaixaDialogo"/> (Canvas da cena), que também chama <see cref="Atualizar"/>.
/// </summary>
public static class Dialogo
{
    public static bool Aberto { get; private set; }

    static Fala[] falas;
    static int indice;
    static float letras;
    static float abertoEm, trocouEm;
    static Action aoFim;
    static int ultimoSom;

    static string dicaQuem, dicaTexto;
    static float dicaAte, dicaDesde;

    // ---- leitura para a caixa de diálogo
    public static Fala FalaAtual => Aberto && falas != null && indice < falas.Length ? falas[indice] : null;
    public static int LetrasVisiveis => FalaAtual == null ? 0 : Mathf.Min((int)letras, FalaAtual.texto.Length);
    public static bool FalaCompleta => FalaAtual != null && LetrasVisiveis >= FalaAtual.texto.Length;
    public static float TrocouEm => trocouEm;
    public static string DicaQuem => dicaQuem;
    public static string DicaTexto => dicaTexto;
    public static float DicaDesde => dicaDesde;
    public static float DicaAte => dicaAte;

    public static void Mostrar(Action fim, params Fala[] lista)
    {
        if (lista == null || lista.Length == 0) { fim?.Invoke(); return; }
        // no celular as instruções falam dos botões da tela, não do teclado
        falas = Entrada.ModoToque ? Array.ConvertAll(lista, f => new Fala(f.quem, ParaToque(f.texto), f.expressao)) : lista;
        indice = 0;
        letras = 0f;
        aoFim = fim;
        Aberto = true;
        abertoEm = Time.unscaledTime;
        abertoEm = trocouEm = Time.unscaledTime;
        ultimoSom = 0;
    }

    /// <summary>Troca os trechos que citam teclas pelos botões da tela. Texto sem esses trechos fica igual.</summary>
    static string ParaToque(string texto) => texto
        .Replace("as setas (ou A e D)", "os botões de seta")
        .Replace("PULAR (Espaço)", "PULAR")
        .Replace("Soco: J ou Z. Chute voador: K ou X.", "Toque em SOCO ou em CHUTE para atacar.");

    public static void Dica(string quem, string texto, float duracao = 4f)
    {
        dicaQuem = quem;
        dicaTexto = Entrada.ModoToque ? ParaToque(texto) : texto;
        dicaDesde = Time.unscaledTime;
        dicaAte = Time.unscaledTime + duracao;
        Som.Tocar("fala", Tom(quem), 0.6f);
    }

    public static void Fechar()
    {
        Aberto = false;
        falas = null;
        dicaAte = 0f;
    }

    /// <summary>O projeto entra em Play sem recarregar os scripts: sem isto, a fala aberta no Play anterior volta.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Zerar()
    {
        Fechar();
        aoFim = null;
    }

    /// <summary>Chamado pela caixa de diálogo a cada quadro (tempo real, funciona com o jogo pausado).</summary>
    public static void Atualizar()
    {
        if (!Aberto) return;
        var f = falas[indice];
        letras += Time.unscaledDeltaTime * 30f;
        int n = Mathf.Min((int)letras, f.texto.Length);
        if (n / 2 > ultimoSom && n < f.texto.Length)
        {
            ultimoSom = n / 2;
            if (f.texto[n - 1] != ' ') Som.Tocar("fala", Tom(f.quem), 0.5f);
        }

        if (Entrada.PularApertou || Entrada.Confirmar || Entrada.SocoApertou) Avancar();
    }

    /// <summary>Mostra a fala inteira ou passa para a próxima (teclado, controle ou clique na caixa).</summary>
    public static void Avancar()
    {
        if (!Aberto || Time.unscaledTime - abertoEm < 0.25f) return;
        var f = falas[indice];
        if (letras < f.texto.Length) { letras = f.texto.Length; return; }
        indice++;
        letras = 0f;
        ultimoSom = 0;
        trocouEm = Time.unscaledTime;
        if (indice >= falas.Length)
        {
            Aberto = false;
            var fim = aoFim;
            aoFim = null;
            GerenteFase.LiberarControleEm(0.2f);
            fim?.Invoke();
        }
    }

    public static float Tom(string quem)
    {
        switch (quem)
        {
            case "Kat": return 1.6f;
            case "Vovó Bigodinha": case "Vovó": case "Narradora": return 0.9f;
            case "Barão Gravatão": return 0.55f;
            case "Tito": return 0.8f;
            case "Sombrinha": return 1.8f;
            case "Mestra Nanquim": return 0.75f;
            case "Pipoca": return 2.1f;
            case "Recepção-Robô": return 1.3f;
            default: return 1.2f;
        }
    }

    public static Sprite Retrato(string quem, string expr)
    {
        var a = Arte.Dados;
        switch (quem)
        {
            case "Kat":
                switch (expr)
                {
                    case "feliz": case "sorrindo": case "fofa": return Arte.Quadro(a.amor, 1);
                    case "carinhosa": case "piscando": return Arte.Quadro(a.amor, 4);
                    case "assustada": case "surpresa": return Arte.Quadro(a.impacto, 3);
                    case "brava": case "determinada": case "pose": case "franzindo": return Arte.Quadro(a.soco, 0);
                    case "desafiadora": return Arte.Quadro(a.chute, 0);
                    case "dormindo": return Arte.Quadro(a.queda, 5);
                    default: return Arte.Quadro(a.idle, 0);
                }
            case "Vovó Bigodinha": case "Vovó": case "Narradora": return Arte.S("vovo");
            case "Barão Gravatão": case "Tito": return Arte.S("barao");
            case "Sombrinha": return Arte.S("sombrinha");
            case "Mestra Nanquim": return Arte.S("mestra");
            case "Pipoca": return Arte.S(expr == "chorando" ? "pipoca_triste" : "pipoca");
            case "Ninja": return Arte.S("ninja_vermelho");
            case "Gato lenhador": return Arte.S("lenhador");
            case "Gatinho": return Arte.S("gatinho");
            case "Recepção-Robô": return Arte.S("robo");
            case "Placa": return Arte.S("placa");
            case "Voz misteriosa": return Arte.S("ninja_olhos");
            default: return null;
        }
    }
}
