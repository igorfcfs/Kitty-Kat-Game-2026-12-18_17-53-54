using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Desenho da interface (IMGUI) no estilo do roteiro (seção 10): fonte arredondada (Fredoka),
/// texto com contorno ameixa grosso, painéis creme de almofada, botões que crescem e ganham orelhinhas.
/// Tudo em coordenadas de uma tela 1080p (a largura acompanha a proporção da janela).
/// </summary>
public static class UIKat
{
    public const float AlturaRef = 1080f;
    public static float Escala => Screen.height / AlturaRef;
    public static float Largura => Screen.width / Escala;
    public static float Altura => AlturaRef;

    static readonly Dictionary<int, GUIStyle> estilos = new Dictionary<int, GUIStyle>();
    static GUIStyle painel, botao, botaoFoco, balao;

    public static void Comecar()
    {
        GUI.matrix = Matrix4x4.Scale(new Vector3(Escala, Escala, 1f));
        GUI.color = Color.white;
    }

    static GUIStyle Estilo(int tamanho, TextAnchor alinhamento, bool quebra)
    {
        int chave = tamanho * 100 + (int)alinhamento * 2 + (quebra ? 1 : 0);
        if (!estilos.TryGetValue(chave, out var e) || e == null)
        {
            e = new GUIStyle(GUI.skin.label)
            {
                font = Arte.Dados.fonte,
                fontSize = tamanho,
                alignment = alinhamento,
                wordWrap = quebra,
                richText = false,
                clipping = TextClipping.Overflow,
            };
            e.fontStyle = Arte.Dados.fonte == null ? FontStyle.Bold : FontStyle.Normal;
            estilos[chave] = e;
        }
        return e;
    }

    /// <summary>Texto com contorno ameixa (3-4 px), como pede o roteiro.</summary>
    public static void Texto(Rect r, string texto, int tamanho, Color cor, TextAnchor alinhamento = TextAnchor.MiddleCenter,
        bool quebra = false, float contorno = 4f, float alfa = 1f)
    {
        var e = Estilo(tamanho, alinhamento, quebra);
        var antes = GUI.color;
        if (contorno > 0f)
        {
            e.normal.textColor = Color.white;
            GUI.color = new Color(Arte.Ameixa.r, Arte.Ameixa.g, Arte.Ameixa.b, alfa);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                var o = new Rect(r.x + Mathf.Cos(a) * contorno, r.y + Mathf.Sin(a) * contorno, r.width, r.height);
                GUI.Label(o, texto, e);
            }
        }
        GUI.color = new Color(cor.r, cor.g, cor.b, cor.a * alfa);
        GUI.Label(r, texto, e);
        GUI.color = antes;
    }

    public static Vector2 Medir(string texto, int tamanho)
    {
        return Estilo(tamanho, TextAnchor.MiddleLeft, false).CalcSize(new GUIContent(texto));
    }

    public static void Painel(Rect r, float alfa = 1f)
    {
        if (painel == null)
        {
            painel = new GUIStyle { border = new RectOffset(56, 56, 56, 56) };
            painel.normal.background = Arte.S("ui_painel").texture;
        }
        var antes = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, alfa);
        GUI.Box(r, GUIContent.none, painel);
        GUI.color = antes;
    }

    public static void Balao(Rect r)
    {
        if (balao == null)
        {
            balao = new GUIStyle { border = new RectOffset(60, 60, 50, 50) };
            balao.normal.background = Arte.S("ui_balao").texture;
        }
        GUI.Box(r, GUIContent.none, balao);
    }

    public static void Retangulo(Rect r, Color cor)
    {
        var antes = GUI.color;
        GUI.color = cor;
        GUI.DrawTexture(r, Arte.Branco);
        GUI.color = antes;
    }

    /// <summary>Desenha um sprite (inclusive um quadro de cartela) num retângulo.</summary>
    public static void Sprite(Rect r, Sprite s, Color cor, bool espelhar = false)
    {
        if (s == null) return;
        var t = s.texture;
        var tr = s.textureRect;
        var uv = new Rect(tr.x / t.width, tr.y / t.height, tr.width / t.width, tr.height / t.height);
        if (espelhar) uv = new Rect(uv.xMax, uv.y, -uv.width, uv.height);
        var antes = GUI.color;
        GUI.color = cor;
        GUI.DrawTextureWithTexCoords(r, t, uv);
        GUI.color = antes;
    }

    /// <summary>Sprite mantendo a proporção, apoiado na base (pés) no ponto dado.</summary>
    public static Rect SpriteNaBase(Vector2 base_, float altura, Sprite s, Color cor, bool espelhar = false)
    {
        if (s == null) return Rect.zero;
        float w = altura * s.textureRect.width / s.textureRect.height;
        var r = new Rect(base_.x - w * 0.5f, base_.y - altura, w, altura);
        Sprite(r, s, cor, espelhar);
        return r;
    }

    public static void SpriteCentro(Vector2 centro, float altura, Sprite s, Color cor, bool espelhar = false)
    {
        if (s == null) return;
        float w = altura * s.textureRect.width / s.textureRect.height;
        Sprite(new Rect(centro.x - w * 0.5f, centro.y - altura * 0.5f, w, altura), s, cor, espelhar);
    }

    /// <summary>Botão de almofada. Em foco cresce 10%, balança e ganha orelhinhas de gato.</summary>
    public static void Botao(Rect r, string texto, bool foco, float tempoFoco = 0f)
    {
        if (botao == null)
        {
            botao = new GUIStyle { border = new RectOffset(60, 60, 50, 50) };
            botao.normal.background = Arte.S("ui_botao").texture;
            botaoFoco = new GUIStyle { border = new RectOffset(60, 60, 50, 50) };
            botaoFoco.normal.background = Arte.S("ui_botao_foco").texture;
        }
        if (foco)
        {
            float s = 1.1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.02f;
            var c = r.center;
            r = new Rect(c.x - r.width * s * 0.5f, c.y - r.height * s * 0.5f, r.width * s, r.height * s);
            float o = r.height * 0.45f;
            Sprite(new Rect(r.x + r.width * 0.1f, r.y - o * 0.7f, o, o), Arte.S("ui_orelha"), Color.white, true);
            Sprite(new Rect(r.xMax - r.width * 0.1f - o, r.y - o * 0.7f, o, o), Arte.S("ui_orelha"), Color.white);
        }
        GUI.Box(r, GUIContent.none, foco ? botaoFoco : botao);
        Texto(r, texto, foco ? 50 : 44, Color.white, TextAnchor.MiddleCenter, false, 4f);
    }

    public static void Fundo(string sprite, float alfa = 1f)
    {
        var s = Arte.S(sprite);
        if (s == null) return;
        float h = Altura, w = Largura;
        float esc = Mathf.Max(w / s.textureRect.width, h / s.textureRect.height);
        float sw = s.textureRect.width * esc, sh = s.textureRect.height * esc;
        Sprite(new Rect((w - sw) * 0.5f, (h - sh) * 0.5f, sw, sh), s, new Color(1f, 1f, 1f, alfa));
    }

    /// <summary>Logo "Kitty Kat" com letras gordinhas rosa, laço no "i" e novelo girando.</summary>
    public static void Logo(Vector2 centro, float tamanho)
    {
        float wob = Mathf.Sin(Time.unscaledTime * 2f) * 4f;
        var r = new Rect(centro.x - 700, centro.y - tamanho * 0.6f + wob, 1400, tamanho * 1.2f);
        Texto(r, "Kitty Kat", (int)tamanho, Arte.Rosa, TextAnchor.MiddleCenter, false, tamanho * 0.07f);
        var med = Medir("Kitty Kat", (int)tamanho);
        float esq = centro.x - med.x * 0.5f;
        float laco = tamanho * 0.35f;
        Sprite(new Rect(esq + med.x * 0.18f - laco * 0.5f, r.y + tamanho * 0.02f, laco, laco), Arte.S("laco"), new Color(1f, 0.55f, 0.8f));
        var nov = Arte.S("novelo");
        float n = tamanho * 0.32f;
        var antes = GUI.matrix;
        var pc = new Vector2(esq + med.x * 0.83f, r.y + r.height * 0.62f);
        GUIUtility.RotateAroundPivot(Time.unscaledTime * 90f, pc * Escala);
        Sprite(new Rect(pc.x - n * 0.5f, pc.y - n * 0.5f, n, n), nov, Color.white);
        GUI.matrix = antes;
        Texto(new Rect(centro.x - 700, r.yMax - tamanho * 0.15f, 1400, tamanho * 0.5f), "e o Novelo Arco-Íris",
            (int)(tamanho * 0.32f), Arte.Amarelo, TextAnchor.MiddleCenter, false, 4f);
    }
}
