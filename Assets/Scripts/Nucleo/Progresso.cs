using UnityEngine;

/// <summary>Opções e progresso salvos no PlayerPrefs (salvamento automático).</summary>
public static class Progresso
{
    public const int TotalFases = 6; // 5 fases + chefe final

    public static float VolumeMusica
    {
        get => PlayerPrefs.GetFloat("kk_vol_musica", 0.8f);
        set { PlayerPrefs.SetFloat("kk_vol_musica", Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }

    public static float VolumeEfeitos
    {
        get => PlayerPrefs.GetFloat("kk_vol_efeitos", 0.8f);
        set { PlayerPrefs.SetFloat("kk_vol_efeitos", Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }

    /// <summary>Modo Ajudinha: 5 corações e buracos não tiram coração.</summary>
    public static bool ModoAjudinha
    {
        get => PlayerPrefs.GetInt("kk_ajudinha", 0) == 1;
        set { PlayerPrefs.SetInt("kk_ajudinha", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static bool TremorDeTela
    {
        get => PlayerPrefs.GetInt("kk_tremor", 1) == 1;
        set { PlayerPrefs.SetInt("kk_tremor", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    /// <summary>Maior fase liberada no mapa (1 a 6).</summary>
    public static int FaseLiberada
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt("kk_fase", 1), 1, TotalFases);
        set { PlayerPrefs.SetInt("kk_fase", Mathf.Clamp(Mathf.Max(value, FaseLiberada), 1, TotalFases)); PlayerPrefs.Save(); }
    }

    public static bool ViuPrologo
    {
        get => PlayerPrefs.GetInt("kk_prologo", 0) == 1;
        set { PlayerPrefs.SetInt("kk_prologo", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static bool Concluida(int fase) => PlayerPrefs.GetInt("kk_ok_" + fase, 0) == 1;

    public static void Concluir(int fase)
    {
        PlayerPrefs.SetInt("kk_ok_" + fase, 1);
        FaseLiberada = fase + 1;
        PlayerPrefs.Save();
    }

    /// <summary>Laços dourados guardados como bits (0..2) por fase.</summary>
    public static int Lacos(int fase) => PlayerPrefs.GetInt("kk_lacos_" + fase, 0);

    public static int ContarLacos(int fase)
    {
        int m = Lacos(fase), n = 0;
        for (int i = 0; i < 3; i++) if ((m & (1 << i)) != 0) n++;
        return n;
    }

    public static void GuardarLacos(int fase, int mascara)
    {
        PlayerPrefs.SetInt("kk_lacos_" + fase, Lacos(fase) | mascara);
        PlayerPrefs.Save();
    }

    public static int TotalLacos()
    {
        int n = 0;
        for (int f = 1; f <= 5; f++) n += ContarLacos(f);
        return n;
    }

    public static bool KatDourada => TotalLacos() >= 15;

    public static void Apagar()
    {
        float m = VolumeMusica, e = VolumeEfeitos;
        PlayerPrefs.DeleteAll();
        VolumeMusica = m; VolumeEfeitos = e;
    }
}
