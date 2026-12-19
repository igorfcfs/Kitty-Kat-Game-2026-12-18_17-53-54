using UnityEngine;

/// <summary>
/// Pombo-Carimbo: voa em onda e derruba carimbos (projétil lento que cai reto), avisando antes.
/// Derrota: pisar ou chute (roteiro 7.1). No chefe final, ao ser pisado, larga um carimbo que a Kat
/// pode jogar no Barão.
/// </summary>
public class PomboCarimbo : Inimigo
{
    public float velocidade = 1.6f;
    public float amplitude = 0.7f;
    public float intervalo = 2.8f;
    public bool largaCarimboItem;
    public System.Action<Vector3> aoLargarCarimbo;
    float proximo;
    float baseY;

    protected override void Awake()
    {
        base.Awake();
        aceitaSoco = false;
        causaDanoAoEncostar = true;
        desenhoOlhaDireita = true;
        baseY = transform.position.y;
        proximo = Time.time + intervalo;
    }

    protected override void Comportamento()
    {
        var p = transform.position;
        p.x += direcao * velocidade * Time.deltaTime;
        if (p.x <= esquerda) { p.x = esquerda; direcao = 1f; }
        if (p.x >= direita) { p.x = direita; direcao = -1f; }
        p.y = baseY + Mathf.Sin(Time.time * 2.5f + posInicial.x) * amplitude;
        transform.position = p;
        Virar(direcao);

        float falta = proximo - Time.time;
        sr.color = falta < 0.45f && Mathf.Repeat(Time.time * 10f, 1f) < 0.5f ? new Color(1f, 0.6f, 0.6f) : Color.white;
        if (falta <= 0f)
        {
            proximo = Time.time + intervalo;
            var pr = Atirar("carimbo", new Vector2(0f, -3f), 0.35f, 0f);
            pr.transform.position = transform.position + Vector3.down * 0.2f;
            Som.Tocar("whoosh", 0.8f, 0.5f);
        }
    }

    protected override void Derrotar()
    {
        if (largaCarimboItem) aoLargarCarimbo?.Invoke(transform.position);
        base.Derrotar();
    }

    public override void Reiniciar()
    {
        base.Reiniciar();
        baseY = posInicial.y;
    }
}
