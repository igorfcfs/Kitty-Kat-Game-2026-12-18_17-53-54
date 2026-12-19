using UnityEngine;

/// <summary>
/// HUD da fase (roteiro 10.4): corações no canto superior esquerdo (pulsam com 1 coração),
/// estrelas no centro (o número "pula" a cada coleta), Laços Dourados à direita, barra do chefe
/// e o nome da fase quando ela começa.
/// </summary>
public class HudKat : MonoBehaviour
{
    string titulo;
    float tituloDesde = -10f;

    public void MostrarTitulo(string texto)
    {
        titulo = texto;
        tituloDesde = Time.unscaledTime;
    }

    public void Desenhar(Jogo jogo)
    {
        var kat = jogo.Kat;
        if (kat == null) return;
        float W = UIKat.Largura;

        // corações
        for (int i = 0; i < kat.VidaMaxima; i++)
        {
            bool cheio = i < kat.Vida;
            float s = 96f;
            if (cheio && kat.Vida == 1) s *= 1f + Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f)) * 0.18f;
            UIKat.SpriteCentro(new Vector2(80 + i * 100, 75), s, Arte.S(cheio ? "ui_coracao" : "ui_coracao_vazio"), Color.white);
        }

        // estrelas
        float pulo = Mathf.Clamp01(1f - (Time.unscaledTime - jogo.EstrelaEm) / 0.25f);
        UIKat.SpriteCentro(new Vector2(W * 0.5f - 90, 75), 90f * (1f + pulo * 0.2f), Arte.S("ui_estrela"), Color.white);
        UIKat.Texto(new Rect(W * 0.5f - 40, 35 - pulo * 12f, 260, 80), "x " + jogo.Estrelas.ToString("000"), (int)(56 + pulo * 10), Color.white, TextAnchor.MiddleLeft);

        // laços dourados
        if (Jogo.FaseAtual <= 5)
        {
            int salvos = Progresso.Lacos(Jogo.FaseAtual) | jogo.LacosNaFase;
            for (int i = 0; i < 3; i++)
            {
                bool tem = (salvos & (1 << i)) != 0;
                float s = tem ? 84f * (1f + Mathf.Sin(Time.unscaledTime * 4f + i) * 0.05f) : 76f;
                UIKat.SpriteCentro(new Vector2(W - 330 + i * 90, 75), s, Arte.S(tem ? "laco" : "ui_laco_vazio"), Color.white);
            }
        }
        UIKat.Texto(new Rect(W - 120, 40, 100, 70), "Esc", 26, Color.white, TextAnchor.MiddleCenter, false, 3f, 0.8f);

        // barra do chefe
        var chefe = Chefe.Atual;
        if (chefe != null && (chefe.Lutando || chefe.Vida > 0) && chefe.VidaMaxima > 0 && chefe.Lutando)
        {
            var r = new Rect(W * 0.5f - 400, 150, 800, 44);
            UIKat.Retangulo(new Rect(r.x - 6, r.y - 6, r.width + 12, r.height + 12), Arte.Ameixa);
            UIKat.Retangulo(r, new Color(0.9f, 0.85f, 0.9f));
            UIKat.Retangulo(new Rect(r.x, r.y, r.width * chefe.Vida / chefe.VidaMaxima, r.height), Arte.Vermelho);
            for (int i = 1; i < chefe.VidaMaxima; i++)
                UIKat.Retangulo(new Rect(r.x + r.width * i / chefe.VidaMaxima - 2, r.y, 4, r.height), Arte.Ameixa);
            UIKat.Texto(new Rect(r.x, r.y - 54, r.width, 50), chefe.nome, 38, Color.white);
        }

        // nome da fase
        float t = Time.unscaledTime - tituloDesde;
        if (t < 3f && !string.IsNullOrEmpty(titulo))
        {
            float a = Mathf.Clamp01(t / 0.3f) * Mathf.Clamp01((3f - t) / 0.5f);
            UIKat.Texto(new Rect(0, 260 - (1f - Mathf.Clamp01(t / 0.3f)) * 60f, W, 120), titulo, 76, Arte.Amarelo, TextAnchor.MiddleCenter, false, 5f, a);
        }
    }
}
