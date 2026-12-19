using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// "Juice" do roteiro (seção 10.5): corações, estrelinhas, fumacinha, poeira, textos que sobem
/// ("Boing!", "Super Fofa!") e hit-stop. Tudo com sprites simples, sem sistema de partículas.
/// </summary>
public static class Efeitos
{
    public class TextoFlutuante
    {
        public Vector3 pos;
        public string texto;
        public Color cor;
        public float nasceu, dura, tamanho;
    }

    public static readonly List<TextoFlutuante> Textos = new List<TextoFlutuante>();
    public static Transform Raiz;

    public static void Coracoes(Vector3 pos, int n, float forca = 2.5f)
    {
        for (int i = 0; i < n; i++)
            Particula(Arte.S("coracao_mini"), pos, Random.insideUnitCircle * forca + Vector2.up * forca, 0.25f, 0.7f, -2f);
    }

    public static void Estrelinhas(Vector3 pos, int n, float forca = 4f)
    {
        for (int i = 0; i < n; i++)
            Particula(Arte.S("estrela_mini"), pos, Random.insideUnitCircle.normalized * forca, 0.22f, 0.45f, 0f, 540f);
    }

    public static void Fumaca(Vector3 pos, float escala = 1f)
    {
        for (int i = 0; i < 4; i++)
            Particula(Arte.S("fumaca"), pos + (Vector3)Random.insideUnitCircle * 0.3f * escala,
                Random.insideUnitCircle * 1.2f + Vector2.up, 0.6f * escala, 0.5f, 0f);
        Som.Tocar("poof");
    }

    public static void Poeira(Vector3 pos, float escala = 0.6f)
    {
        Particula(Arte.S("poeira"), pos + Vector3.left * 0.3f, new Vector2(-1.2f, 0.4f), 0.5f * escala, 0.35f, 0f);
        Particula(Arte.S("poeira"), pos + Vector3.right * 0.3f, new Vector2(1.2f, 0.4f), 0.5f * escala, 0.35f, 0f);
    }

    public static void Texto(Vector3 pos, string texto, Color cor, float tamanho = 44f, float dura = 1f)
    {
        Textos.Add(new TextoFlutuante { pos = pos, texto = texto, cor = cor, nasceu = Time.time, dura = dura, tamanho = tamanho });
    }

    public static void Limpar()
    {
        Textos.Clear();
    }

    static void Particula(Sprite s, Vector3 pos, Vector2 vel, float escala, float vida, float gravidade, float giro = 0f)
    {
        var go = new GameObject("fx");
        if (Raiz != null) go.transform.SetParent(Raiz, true);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * escala;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 40;
        var p = go.AddComponent<Particula>();
        p.vel = vel; p.vida = vida; p.gravidade = gravidade; p.giro = giro;
    }

    // ---- hit-stop: congela o jogo por um instante (0,05 s no pisão).
    static float paradoAte;
    public static void HitStop(float segundos)
    {
        if (Time.timeScale == 0f) return;
        paradoAte = Time.unscaledTime + segundos;
        Time.timeScale = 0.02f;
    }

    /// <summary>Chamado pelo Jogo a cada quadro.</summary>
    public static void AtualizarHitStop()
    {
        if (paradoAte > 0f && Time.unscaledTime >= paradoAte)
        {
            paradoAte = 0f;
            if (Time.timeScale > 0f) Time.timeScale = 1f;
        }
    }
}
