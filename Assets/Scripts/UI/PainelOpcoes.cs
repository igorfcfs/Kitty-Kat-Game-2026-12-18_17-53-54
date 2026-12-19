using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Painel de Opções (título e pausa): volumes, Modo Ajudinha, tremor de tela, prólogo e apagar progresso.</summary>
public class PainelOpcoes : MonoBehaviour
{
    public Slider musica;
    public Slider efeitos;
    public Toggle ajudinha;
    public Toggle tremor;
    public Text textoAjudinha;
    public Text textoTremor;
    [Tooltip("Escondido na pausa (só aparece no título).")]
    public Button verPrologo;
    public Button apagar;
    public Button voltar;
    [Tooltip("Chamado quando o painel fecha (quem abriu volta a selecionar o próprio botão).")]
    public UnityEvent aoFechar;

    bool ligado;

    /// <summary>Quadro em que algum painel de opções fechou (para o Esc não fechar a pausa junto).</summary>
    public static int FechouNoQuadro = -1;

    void Awake()
    {
        musica.onValueChanged.AddListener(v => { Progresso.VolumeMusica = v; });
        efeitos.onValueChanged.AddListener(v => { Progresso.VolumeEfeitos = v; if (ligado) Som.Plim(); });
        ajudinha.onValueChanged.AddListener(v => { Progresso.ModoAjudinha = v; Atualizar(); });
        tremor.onValueChanged.AddListener(v => { Progresso.TremorDeTela = v; Atualizar(); if (v) CameraKat.Tremer(0.2f, 0.2f); });
    }

    void OnEnable()
    {
        ligado = false;
        musica.SetValueWithoutNotify(Progresso.VolumeMusica);
        efeitos.SetValueWithoutNotify(Progresso.VolumeEfeitos);
        ajudinha.SetIsOnWithoutNotify(Progresso.ModoAjudinha);
        tremor.SetIsOnWithoutNotify(Progresso.TremorDeTela);
        Atualizar();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(musica.gameObject);
        ligado = true;
    }

    void Update()
    {
        if (Entrada.Voltar || Entrada.PausaApertou) Fechar();
    }

    void Atualizar()
    {
        if (textoAjudinha != null) textoAjudinha.text = Progresso.ModoAjudinha ? "Sim (5 corações)" : "Não";
        if (textoTremor != null) textoTremor.text = Progresso.TremorDeTela ? "Ligado" : "Desligado";
    }

    public void VerPrologo()
    {
        Fluxo.PrologoVoltaAoTitulo = true;
        Fluxo.Carregar(Fluxo.Prologo);
    }

    public void ApagarProgresso()
    {
        Progresso.Apagar();
        OnEnable();
        Dialogo.Dica("Vovó Bigodinha", "Progresso apagado. Tudo novinho!");
    }

    public void Fechar()
    {
        if (!gameObject.activeSelf) return;
        gameObject.SetActive(false);
        FechouNoQuadro = Time.frameCount;
        aoFechar?.Invoke();
    }
}
