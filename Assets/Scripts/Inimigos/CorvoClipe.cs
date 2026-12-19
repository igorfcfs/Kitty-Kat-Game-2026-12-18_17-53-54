using System.Collections;
using UnityEngine;

/// <summary>
/// Corvo-Clipe: fica no galho; quando a Kat passa embaixo, avisa (treme 0,4 s), mergulha em diagonal
/// e volta. Derrota: pisar ou chute (roteiro 7.1).
/// </summary>
public class CorvoClipe : Inimigo
{
    bool atacando;

    protected override void Awake()
    {
        base.Awake();
        aceitaSoco = false;
        desenhoOlhaDireita = true;
    }

    protected override void Comportamento()
    {
        if (atacando || kat == null) return;
        Virar(LadoKat);
        if (DistanciaKat < 3.5f && kat.Pos.y < transform.position.y - 1f)
            StartCoroutine(Mergulho());
    }

    IEnumerator Mergulho()
    {
        atacando = true;
        var perch = transform.position;
        Som.Tocar("ei", 1.4f);
        float t = 0f;
        while (t < 0.45f) // aviso
        {
            t += Time.deltaTime;
            transform.position = perch + (Vector3)Random.insideUnitCircle * 0.05f;
            yield return null;
        }
        var alvo = new Vector3(kat.Pos.x + LadoKat * 1.5f, kat.Pos.y + 0.3f, 0f);
        t = 0f;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(perch, alvo, Mathf.SmoothStep(0f, 1f, t / 0.6f));
            yield return null;
        }
        yield return new WaitForSeconds(0.25f);
        var ponto = transform.position;
        t = 0f;
        while (t < 0.9f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(ponto, perch, Mathf.SmoothStep(0f, 1f, t / 0.9f));
            yield return null;
        }
        yield return new WaitForSeconds(1.5f);
        atacando = false;
    }

    public override void Reiniciar()
    {
        base.Reiniciar();
        atacando = false;
    }
}
