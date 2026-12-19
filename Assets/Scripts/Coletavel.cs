using System.Collections;
using UnityEngine;

/// <summary>
/// Itens (roteiro 8.8): Estrela (+1; a cada 100, coração extra), Coração (recupera 1),
/// Laço Dourado (3 por fase), Fita do Novelo (termina a fase) e Carimbo (chefe final: soco perto joga no Barão).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Coletavel : MonoBehaviour
{
    public enum Tipo { Estrela, Coracao, Laco, Fita, Carimbo }

    public Tipo tipo = Tipo.Estrela;
    [Tooltip("Laço Dourado: qual dos 3 (0, 1 ou 2).")]
    public int indiceLaco;
    public float raio = 0.55f;
    public bool flutua = true;

    KatController kat;
    SpriteRenderer sr;
    Vector3 posicaoBase;
    Vector3 escalaBase;
    bool pego;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        posicaoBase = transform.position;
        escalaBase = transform.localScale;
    }

    void Start()
    {
        kat = FindAnyObjectByType<KatController>();
        // Laço Dourado já achado numa jogada anterior: aparece transparente e não conta de novo.
        if (tipo == Tipo.Laco && (Progresso.Lacos(GerenteFase.FaseAtual) & (1 << indiceLaco)) != 0)
        {
            sr.color = new Color(1f, 1f, 1f, 0.3f);
            pego = true;
        }
    }

    void Update()
    {
        if (pego) return;
        if (kat == null) { kat = FindAnyObjectByType<KatController>(); if (kat == null) return; }

        if (flutua)
        {
            transform.position = posicaoBase + Vector3.up * Mathf.Sin(Time.time * 3f + posicaoBase.x) * 0.12f;
            if (tipo == Tipo.Estrela)
                transform.localScale = new Vector3(escalaBase.x * Mathf.Cos(Time.time * 2f + posicaoBase.x), escalaBase.y, escalaBase.z);
            else if (tipo == Tipo.Laco)
                transform.localScale = escalaBase * (1f + Mathf.Sin(Time.time * 5f) * 0.08f);
        }
        if (kat.Morta || kat.Comemorando) return;

        var a = kat.Area;
        var c = (Vector2)transform.position;
        float dx = Mathf.Max(a.xMin - c.x, 0f, c.x - a.xMax);
        float dy = Mathf.Max(a.yMin - c.y, 0f, c.y - a.yMax);
        float alcance = tipo == Tipo.Carimbo ? 1.6f : raio;
        if (dx * dx + dy * dy > alcance * alcance) return;

        switch (tipo)
        {
            case Tipo.Coracao:
                if (kat.Vida >= kat.VidaMaxima) return; // vida cheia: deixa para depois
                kat.Curar(1);
                Som.Tocar("harpa", 1.3f, 0.7f);
                Efeitos.Coracoes(transform.position, 5);
                break;
            case Tipo.Estrela:
                GerenteFase.I?.GanharEstrelas(1);
                Som.Plim();
                break;
            case Tipo.Laco:
                GerenteFase.I?.PegarLaco(indiceLaco);
                Som.Tocar("harpa");
                Efeitos.Estrelinhas(transform.position, 8);
                Efeitos.Texto(transform.position + Vector3.up, "Laço Dourado!", Arte.Amarelo, 48f, 1.2f);
                break;
            case Tipo.Fita:
                GerenteFase.I?.FimDeFase();
                Efeitos.Coracoes(transform.position, 12, 4f);
                break;
            case Tipo.Carimbo:
                if (!Entrada.SocoApertou) return;
                ChefeBarao.Atual?.CarimboJogado(transform.position);
                break;
        }
        StartCoroutine(Pegar());
    }

    IEnumerator Pegar()
    {
        pego = true;
        float t = 0f;
        var inicio = transform.position;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            float k = t / 0.3f;
            transform.position = inicio + Vector3.up * k * 0.8f;
            transform.localScale = escalaBase * (1f + 0.6f * k);
            sr.color = new Color(1f, 1f, 1f, 1f - k);
            yield return null;
        }
        sr.enabled = false;
        if (tipo == Tipo.Carimbo) Destroy(gameObject);
    }
}
