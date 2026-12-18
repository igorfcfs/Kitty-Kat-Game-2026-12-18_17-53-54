using System.Collections;
using UnityEngine;

/// <summary>
/// Item que a Kat pega ao passar por cima. Estrela soma pontos; coração devolve 1 de vida.
/// Volta a aparecer depois de alguns segundos.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Coletavel : MonoBehaviour
{
    public enum Tipo { Estrela, Coracao }

    public Tipo tipo = Tipo.Estrela;
    [Tooltip("Distância horizontal para a Kat pegar o item.")]
    public float alcance = 0.7f;
    public float tempoParaVoltar = 6f;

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
    }

    void Update()
    {
        if (pego) return;

        // Flutua e gira devagar.
        transform.position = posicaoBase + Vector3.up * Mathf.Sin(Time.time * 3f + posicaoBase.x) * 0.15f;
        transform.localScale = new Vector3(escalaBase.x * Mathf.Cos(Time.time * 2f), escalaBase.y, escalaBase.z);

        if (kat == null || kat.Morta) return;
        if (Mathf.Abs(kat.transform.position.x - transform.position.x) > alcance) return;

        if (tipo == Tipo.Coracao)
        {
            if (kat.Vida >= kat.vidaMaxima) return; // vida cheia: deixa o coração para depois
            kat.Curar(1);
        }
        else
        {
            kat.GanharEstrela();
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
        yield return new WaitForSeconds(tempoParaVoltar);
        transform.localScale = escalaBase;
        sr.color = Color.white;
        sr.enabled = true;
        pego = false;
    }
}
