using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Tela-título: JOGAR (prólogo na primeira vez, depois o mapa), OPÇÕES e SAIR.</summary>
public class MenuTitulo : MonoBehaviour
{
    public GameObject menu;
    public Button botaoJogar;
    public Button botaoOpcoes;
    public PainelOpcoes opcoes;

    void Start()
    {
        Time.timeScale = 1f;
        if (opcoes != null) opcoes.gameObject.SetActive(false);
#if UNITY_WEBGL && !UNITY_EDITOR
        // no navegador se sai fechando a aba: o botão SAIR some
        foreach (var b in menu.GetComponentsInChildren<Button>(true))
            for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
                if (b.onClick.GetPersistentMethodName(i) == nameof(Sair)) b.gameObject.SetActive(false);
#endif
        Selecionar(botaoJogar);
    }

    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(s.gameObject);
    }

    void Update()
    {
        // se o mouse clicou no vazio, o teclado volta a ter um botão selecionado
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && menu.activeSelf &&
            (Entrada.Cima || Entrada.Baixo || Entrada.Confirmar))
            Selecionar(botaoJogar);
    }

    public void Jogar()
    {
        if (!Progresso.ViuPrologo)
        {
            Fluxo.PrologoVoltaAoTitulo = false;
            Fluxo.Carregar(Fluxo.Prologo);
        }
        else Fluxo.Carregar(Fluxo.Mapa);
    }

    public void AbrirOpcoes()
    {
        menu.SetActive(false);
        opcoes.gameObject.SetActive(true);
    }

    /// <summary>Ligado ao "aoFechar" do painel de opções.</summary>
    public void OpcoesFechadas()
    {
        menu.SetActive(true);
        Selecionar(botaoOpcoes);
    }

    public void Sair() => Fluxo.Sair();
}
