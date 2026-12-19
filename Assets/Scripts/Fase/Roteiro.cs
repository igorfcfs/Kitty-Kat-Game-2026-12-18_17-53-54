using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Um passo de um <see cref="Roteiro"/>. Cada tipo usa só alguns campos (o Inspector mostra os que importam).
/// </summary>
[Serializable]
public class Passo
{
    public enum Tipo
    {
        Falar, Dica, TextoNaKat, TextoNoMundo, TocarSom, MudarCor, MudarSprite, Ativar, Desativar,
        Fumaca, SumirComFumaca, Posicionar, Coracoes, TravarArena, ComecarChefe, TerminarChefe,
        FimDeFase, FimDoJogo, Esperar, ChamarEvento
    }

    public Tipo tipo;
    [Tooltip("Falar: a conversa inteira. Dica: só a primeira fala é usada.")]
    public Fala[] falas;
    [Tooltip("Texto flutuante ou nome do som.")]
    public string texto;
    public Color cor = Color.white;
    [Tooltip("Tamanho do texto, tom do som, segundos de espera ou quantidade de corações.")]
    public float numero = 1f;
    [Tooltip("Posição (no mundo, ou relativa à referência) / posição da câmera na arena / deslocamento da fumaça.")]
    public Vector3 posicao;
    public Vector3 rotacao;
    public GameObject alvo;
    [Tooltip("Posicionar: a posição fica relativa a este objeto.")]
    public Transform referencia;
    public Sprite sprite;
    public Chefe chefe;
    [Tooltip("Travar arena: X mínimo e máximo onde a Kat pode andar.")]
    public Vector2 arena;
    public UnityEvent evento;

    public static Passo Fala(params Fala[] falas) => new Passo { tipo = Tipo.Falar, falas = falas };
}

/// <summary>
/// Sequência de acontecimentos de uma fase (conversas, dicas, chefes, efeitos), editável no Inspector.
/// É disparada por um <see cref="Gatilho"/>, pelo <see cref="GerenteFase"/> (começo da fase) ou por um chefe vencido.
/// </summary>
public class Roteiro : MonoBehaviour
{
    public List<Passo> passos = new List<Passo>();
    public bool Rodando { get; private set; }

    public void Executar()
    {
        if (Rodando || !isActiveAndEnabled) return;
        StartCoroutine(Rodar());
    }

    IEnumerator Rodar()
    {
        Rodando = true;
        foreach (var p in passos)
            if (p != null) yield return ExecutarPasso(p);
        Rodando = false;
    }

    IEnumerator ExecutarPasso(Passo p)
    {
        var fase = GerenteFase.I;
        switch (p.tipo)
        {
            case Passo.Tipo.Falar:
                bool acabou = false;
                Dialogo.Mostrar(() => acabou = true, p.falas);
                while (!acabou) yield return null;
                break;
            case Passo.Tipo.Dica:
                if (p.falas != null && p.falas.Length > 0) Dialogo.Dica(p.falas[0].quem, p.falas[0].texto);
                break;
            case Passo.Tipo.TextoNaKat:
                if (fase != null && fase.kat != null)
                    Efeitos.Texto(fase.kat.transform.position + Vector3.up * 2.3f, p.texto, p.cor, p.numero, 1.5f);
                break;
            case Passo.Tipo.TextoNoMundo:
                Efeitos.Texto(p.posicao, p.texto, p.cor, p.numero, 3f);
                break;
            case Passo.Tipo.TocarSom:
                Som.Tocar(p.texto, p.numero <= 0f ? 1f : p.numero);
                break;
            case Passo.Tipo.MudarCor:
                if (p.alvo != null && p.alvo.TryGetComponent<SpriteRenderer>(out var sr)) sr.color = p.cor;
                break;
            case Passo.Tipo.MudarSprite:
                if (p.alvo != null && p.alvo.TryGetComponent<SpriteRenderer>(out var sr2)) sr2.sprite = p.sprite;
                break;
            case Passo.Tipo.Ativar:
                if (p.alvo != null) p.alvo.SetActive(true);
                break;
            case Passo.Tipo.Desativar:
                if (p.alvo != null) p.alvo.SetActive(false);
                break;
            case Passo.Tipo.Fumaca:
                if (p.alvo != null) Efeitos.Fumaca(p.alvo.transform.position + p.posicao);
                break;
            case Passo.Tipo.SumirComFumaca:
                if (p.alvo != null)
                {
                    Efeitos.Fumaca(p.alvo.transform.position + Vector3.up);
                    Som.Tocar("poof");
                    p.alvo.SetActive(false);
                }
                break;
            case Passo.Tipo.Posicionar:
                if (p.alvo != null)
                {
                    p.alvo.transform.position = (p.referencia != null ? p.referencia.position : Vector3.zero) + p.posicao;
                    p.alvo.transform.rotation = Quaternion.Euler(p.rotacao);
                }
                break;
            case Passo.Tipo.Coracoes:
                if (p.alvo != null) Efeitos.Coracoes(p.alvo.transform.position, Mathf.Max(1, (int)p.numero));
                break;
            case Passo.Tipo.TravarArena:
                fase?.TravarArena(p.arena.x, p.arena.y, p.posicao);
                break;
            case Passo.Tipo.ComecarChefe:
                if (p.chefe != null) fase?.ComecarChefe(p.chefe);
                break;
            case Passo.Tipo.TerminarChefe:
                fase?.TerminarChefe();
                break;
            case Passo.Tipo.FimDeFase:
                fase?.FimDeFase();
                break;
            case Passo.Tipo.FimDoJogo:
                fase?.FimDoJogo();
                break;
            case Passo.Tipo.Esperar:
                yield return new WaitForSecondsRealtime(p.numero);
                break;
            case Passo.Tipo.ChamarEvento:
                p.evento?.Invoke();
                break;
        }
    }
}
