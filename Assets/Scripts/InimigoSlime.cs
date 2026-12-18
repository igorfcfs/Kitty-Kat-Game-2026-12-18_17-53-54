using System.Collections;
using UnityEngine;

/// <summary>
/// Inimigo simulado: patrulha de um lado para o outro, machuca a Kat ao encostar
/// e leva dano dos socos e chutes dela. Depois de derrotado, volta após alguns segundos.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class InimigoSlime : MonoBehaviour
{
    public int vidaMaxima = 2;
    public float velocidade = 1.2f;
    public float patrulhaEsquerda = -6f;
    public float patrulhaDireita = 6f;
    [Tooltip("Distância horizontal em que ele encosta na Kat.")]
    public float alcanceContato = 0.9f;
    [Tooltip("Distância horizontal em que o soco/chute da Kat o acerta.")]
    public float alcanceGolpe = 1.8f;
    public float tempoParaVoltar = 4f;

    KatController kat;
    SpriteRenderer sr;
    Vector3 escalaBase;
    Vector3 posicaoInicial;
    int vida;
    float direcao = -1f;
    int ultimoGolpe = -1;
    bool derrotado;
    float atordoadoAte;
    Coroutine rotina;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        escalaBase = transform.localScale;
        posicaoInicial = transform.position;
        vida = vidaMaxima;
    }

    void Start()
    {
        kat = FindAnyObjectByType<KatController>();
    }

    void Update()
    {
        if (derrotado) return;

        // "Respira" para parecer vivo.
        float s = Mathf.Sin(Time.time * 8f + posicaoInicial.x) * 0.06f;
        transform.localScale = new Vector3(escalaBase.x * (1f - s), escalaBase.y * (1f + s), escalaBase.z);

        if (Time.time >= atordoadoAte)
        {
            var p = transform.position;
            p.x += direcao * velocidade * Time.deltaTime;
            if (p.x <= patrulhaEsquerda) { p.x = patrulhaEsquerda; direcao = 1f; }
            if (p.x >= patrulhaDireita) { p.x = patrulhaDireita; direcao = -1f; }
            transform.position = p;
            sr.flipX = direcao < 0f; // o desenho olha para a direita
        }

        if (kat == null || kat.Morta) return;

        float dx = transform.position.x - kat.transform.position.x;

        // A Kat acertou?
        if (kat.GolpeAtivo && kat.GolpeId != ultimoGolpe && Mathf.Abs(dx) <= alcanceGolpe &&
            (kat.OlhandoDireita ? dx >= -0.2f : dx <= 0.2f))
        {
            ultimoGolpe = kat.GolpeId;
            LevarGolpe(Mathf.Sign(dx == 0f ? 1f : dx));
            return;
        }

        // Encostou na Kat?
        if (Mathf.Abs(dx) <= alcanceContato && Time.time >= atordoadoAte)
            kat.ReceberDano(1, transform.position.x);
    }

    void LevarGolpe(float lado)
    {
        vida--;
        atordoadoAte = Time.time + 0.5f;
        if (rotina != null) StopCoroutine(rotina);
        rotina = StartCoroutine(vida <= 0 ? Derrota() : Piscar(lado));
    }

    IEnumerator Piscar(float lado)
    {
        float t = 0f;
        var inicio = transform.position;
        var fim = inicio + Vector3.right * lado * 0.8f;
        fim.x = Mathf.Clamp(fim.x, patrulhaEsquerda, patrulhaDireita);
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(inicio, fim, t / 0.25f);
            sr.color = Color.Lerp(new Color(1f, 0.4f, 0.4f), Color.white, t / 0.25f);
            yield return null;
        }
        sr.color = Color.white;
    }

    IEnumerator Derrota()
    {
        derrotado = true;
        float t = 0f;
        while (t < 0.4f)
        {
            t += Time.deltaTime;
            float k = t / 0.4f;
            transform.localScale = new Vector3(escalaBase.x * (1f + 0.5f * k), escalaBase.y * (1f - 0.8f * k), escalaBase.z);
            sr.color = new Color(1f, 1f, 1f, 1f - k);
            yield return null;
        }
        sr.enabled = false;
        yield return new WaitForSeconds(tempoParaVoltar);
        Reiniciar();
    }

    public void Reiniciar()
    {
        if (rotina != null) StopCoroutine(rotina);
        rotina = null;
        derrotado = false;
        vida = vidaMaxima;
        atordoadoAte = Time.time + 1f;
        transform.position = posicaoInicial;
        transform.localScale = escalaBase;
        sr.enabled = true;
        sr.color = Color.white;
    }
}
