using System.Collections;
using UnityEngine;

/// <summary>
/// Ninja Kunai (faixa azul): some numa fumacinha e reaparece atrás da Kat; os olhos aparecem 0,6 s
/// antes; depois dá uma investida curta. Vida 2 (roteiro 7.2).
/// </summary>
public class NinjaKunai : Inimigo
{
    bool agindo;

    protected override void Awake()
    {
        base.Awake();
        ehNinja = true;
        vidaMaxima = 2;
        Vida = 2;
        desenhoOlhaDireita = false;
    }

    protected override void Comportamento()
    {
        if (agindo || kat == null) return;
        Virar(LadoKat);
        if (DistanciaKat < 6f && Mathf.Abs(kat.Pos.y - transform.position.y) < 2f) StartCoroutine(Ataque());
    }

    IEnumerator Ataque()
    {
        agindo = true;
        yield return new WaitForSeconds(0.5f);
        Efeitos.Fumaca(Area.center, 0.8f);
        sr.enabled = false;
        causaDanoAoEncostar = false;
        pisavel = false;
        aceitaChute = aceitaSoco = false;
        yield return new WaitForSeconds(0.7f);

        float atras = kat.OlhandoDireita ? -2.2f : 2.2f;
        float x = Mathf.Clamp(kat.Pos.x + atras, esquerda, direita);
        transform.position = new Vector3(x, posInicial.y, 0f);
        sr.enabled = true;
        sr.sprite = Arte.S("ninja_olhos");
        yield return new WaitForSeconds(0.6f); // aviso: só os olhos

        sr.sprite = spriteBase;
        Efeitos.Fumaca(Area.center, 0.6f);
        causaDanoAoEncostar = pisavel = aceitaChute = aceitaSoco = true;
        float dir = LadoKat;
        Virar(dir);
        Som.Tocar("whoosh", 1.2f);
        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            var p = transform.position;
            p.x = Mathf.Clamp(p.x + dir * 8f * Time.deltaTime, esquerda, direita);
            transform.position = p;
            yield return null;
        }
        yield return new WaitForSeconds(1.4f);
        agindo = false;
    }

    public override void Reiniciar()
    {
        base.Reiniciar();
        agindo = false;
        causaDanoAoEncostar = pisavel = aceitaChute = aceitaSoco = true;
    }
}
