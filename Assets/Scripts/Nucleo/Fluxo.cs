using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Navegação entre as cenas do jogo (Assets/Scenes). Os nomes aqui precisam bater com os arquivos
/// .unity que estão no Build Profiles / Build Settings.
/// </summary>
public static class Fluxo
{
    public const string Titulo = "00_Titulo";
    public const string Prologo = "01_Prologo";
    public const string Mapa = "02_Mapa";
    public const string Epilogo = "09_Epilogo";
    public const string Creditos = "10_Creditos";

    /// <summary>Cena de cada fase (índice 1 a 6; a 6 é a luta com o Barão).</summary>
    public static readonly string[] Fases =
    {
        "", "03_Fase1_CamposDoRonrom", "04_Fase2_BosqueDosNovelos", "05_Fase3_NuvensDeAlgodaoDoce",
        "06_Fase4_TelhadosDeNanquim", "07_Fase5_TorreGravatao", "08_Fase6_SalaDaPresidencia"
    };

    public static readonly string[] NomesFases =
    {
        "", "Campos do Ronrom", "Bosque dos Novelos", "Nuvens de Algodão-Doce",
        "Telhados de Nanquim", "Torre Gravatão S.A.", "Sala da Presidência"
    };

    /// <summary>Fase em que a Kat aparece no mapa (a última jogada, ou a próxima depois de vencer).</summary>
    public static int FaseNoMapa = 1;

    /// <summary>O prólogo foi aberto pelas Opções: no fim, volta para o título em vez do mapa.</summary>
    public static bool PrologoVoltaAoTitulo;

    public static void Carregar(string cena)
    {
        Time.timeScale = 1f;
        Dialogo.Fechar();
        Efeitos.Limpar();
        SceneManager.LoadScene(cena);
    }

    public static void IrParaFase(int fase)
    {
        fase = Mathf.Clamp(fase, 1, Fases.Length - 1);
        FaseNoMapa = fase;
        Carregar(Fases[fase]);
    }

    public static void Sair()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif !UNITY_WEBGL // no navegador não há o que fechar: sair travaria o jogo na página
        Application.Quit();
#endif
    }
}
