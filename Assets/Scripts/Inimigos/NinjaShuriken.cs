using UnityEngine;

/// <summary>
/// Ninja Shuriken (faixa vermelha): fica em cima de chaminés e lança 1 shuriken lenta e reta.
/// Recarrega 2 s. Aviso: olhos piscam amarelo + "tsc!". Vida 1 (roteiro 7.2).
/// </summary>
public class NinjaShuriken : Inimigo
{
    public float recarga = 2f;
    public float alcance = 9f;
    float proximo;

    protected override void Awake()
    {
        base.Awake();
        ehNinja = true;
        desenhoOlhaDireita = false;
    }

    protected override void Comportamento()
    {
        Respirar(0.02f);
        if (kat == null) return;
        Virar(LadoKat);
        if (DistanciaKat > alcance) { proximo = Time.time + 0.6f; return; }

        float falta = proximo - Time.time;
        sr.color = falta < 0.5f && Mathf.Repeat(Time.time * 10f, 1f) < 0.5f ? new Color(1f, 0.95f, 0.4f) : Color.white;
        if (falta < 0.5f && falta + Time.deltaTime >= 0.5f) Som.Tocar("tsc");
        if (falta <= 0f)
        {
            proximo = Time.time + recarga;
            var dir = ((Vector2)kat.Area.center - (Vector2)transform.position - Vector2.up * 0.8f).normalized;
            if (Mathf.Abs(dir.y) > 0.5f) dir = new Vector2(LadoKat, Mathf.Sign(dir.y) * 0.5f).normalized;
            Atirar("shuriken", dir * 4f);
            Som.Tocar("whoosh", 1.5f, 0.6f);
        }
    }
}
