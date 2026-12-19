using System.Collections.Generic;
using UnityEngine;

/// <summary>Acesso rápido à arte do jogo pelo nome do arquivo (sem extensão).</summary>
public static class Arte
{
    static KatArt dados;
    static Dictionary<string, Sprite> mapa;
    static Sprite quadrado;
    static Texture2D branco;

    public static KatArt Dados
    {
        get
        {
            if (dados == null)
            {
                dados = Resources.Load<KatArt>("KatArt");
                if (dados == null)
                {
                    Debug.LogError("[Kitty Kat] Assets/Resources/KatArt.asset não existe. Use o menu Kitty Kat > Montar Jogo Completo.");
                    dados = ScriptableObject.CreateInstance<KatArt>();
                }
            }
            return dados;
        }
    }

    public static Texture2D Branco
    {
        get
        {
            if (branco == null)
            {
                branco = new Texture2D(4, 4);
                var px = new Color[16];
                for (int i = 0; i < px.Length; i++) px[i] = Color.white;
                branco.SetPixels(px);
                branco.Apply();
            }
            return branco;
        }
    }

    /// <summary>Sprite pelo nome. Se não existir, devolve um quadrado branco (e avisa uma vez).</summary>
    public static Sprite S(string nome)
    {
        if (mapa == null)
        {
            mapa = new Dictionary<string, Sprite>();
            foreach (var s in Dados.pecas)
                if (s != null) mapa[s.name] = s;
            if (Dados.estrela != null) mapa["estrela"] = Dados.estrela;
            if (Dados.coracao != null) mapa["coracao"] = Dados.coracao;
            if (Dados.grudinho != null) mapa["grudinho"] = Dados.grudinho;
        }
        if (mapa.TryGetValue(nome, out var sp)) return sp;
        Debug.LogWarning("[Kitty Kat] Sprite não encontrado: " + nome);
        if (quadrado == null)
            quadrado = Sprite.Create(Branco, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0f), 4f);
        mapa[nome] = quadrado;
        return quadrado;
    }

    public static Sprite Quadro(Sprite[] lista, int i)
    {
        if (lista == null || lista.Length == 0) return S("ui_branco");
        return lista[Mathf.Clamp(i, 0, lista.Length - 1)];
    }

    public static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out var c);
        return c;
    }

    // Paleta do roteiro (seção 10.2)
    public static readonly Color Rosa = new Color(1f, 0.31f, 0.64f);
    public static readonly Color Lilas = new Color(0.61f, 0.42f, 1f);
    public static readonly Color Amarelo = new Color(1f, 0.82f, 0.25f);
    public static readonly Color Menta = new Color(0.31f, 0.84f, 0.65f);
    public static readonly Color Creme = new Color(1f, 0.96f, 0.9f);
    public static readonly Color Ameixa = new Color(0.23f, 0.12f, 0.29f);
    public static readonly Color Vermelho = new Color(0.88f, 0.22f, 0.24f);
    public static readonly Color Cinza = new Color(0.6f, 0.6f, 0.65f);
}
