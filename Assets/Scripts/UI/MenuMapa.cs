using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Mapa de Catland: um botão por fase (as bloqueadas ficam cinza), a Kat andando até a fase em foco
/// e o painel com o nome e os Laços Dourados já achados.
/// </summary>
public class MenuMapa : MonoBehaviour
{
    [Tooltip("Botões das fases 1 a 6, em ordem.")]
    public Button[] fases;
    [Tooltip("Estrelinha de 'fase concluída' de cada botão.")]
    public GameObject[] concluidas;
    [Tooltip("Pontinhos do caminho entre as fases (grupo i = entre a fase i+1 e i+2).")]
    public Transform[] caminhos;
    public RectTransform kat;
    public Text nomeFase;
    public GameObject grupoLacos;
    public Image[] lacos;
    public Sprite lacoCheio, lacoVazio;
    public Text contagemLacos;
    public Text textoChefe;
    public Button voltar;
    public Color corCaminhoFeito = new Color(1f, 0.31f, 0.64f);
    public Color corCaminhoFechado = new Color(0.55f, 0.55f, 0.6f);

    int foco = 1;
    float abriuEm;

    void Start()
    {
        Time.timeScale = 1f;
        abriuEm = Time.unscaledTime;
        int lib = Progresso.FaseLiberada;
        for (int i = 0; i < fases.Length; i++)
        {
            int n = i + 1;
            bool liberada = n <= lib;
            fases[i].interactable = liberada;
            var img = fases[i].GetComponent<Image>();
            if (img != null) img.color = liberada ? Color.white : new Color(0.6f, 0.6f, 0.65f);
            if (concluidas != null && i < concluidas.Length && concluidas[i] != null) concluidas[i].SetActive(Progresso.Concluida(n));
        }
        if (caminhos != null)
            for (int i = 0; i < caminhos.Length; i++)
                foreach (var g in caminhos[i].GetComponentsInChildren<Graphic>())
                    g.color = i + 1 < lib ? corCaminhoFeito : corCaminhoFechado;

        foco = Mathf.Clamp(Fluxo.FaseNoMapa, 1, lib);
        if (!Progresso.Concluida(foco) && foco < lib) foco = lib;
        kat.position = fases[foco - 1].transform.position;
        Selecionar(fases[foco - 1]);
        MostrarInfo();
    }

    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(s.gameObject);
    }

    void Update()
    {
        var sel = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        for (int i = 0; i < fases.Length; i++)
            if (sel == fases[i].gameObject && foco != i + 1) { foco = i + 1; MostrarInfo(); }
        if (sel == null && (Entrada.Esquerda || Entrada.Direita || Entrada.Cima || Entrada.Baixo)) Selecionar(fases[foco - 1]);

        // a Kat anda pelo mapa até a fase em foco
        var alvo = fases[foco - 1].transform.position;
        kat.position = Vector3.MoveTowards(kat.position, alvo, Time.unscaledDeltaTime * 1400f * Mathf.Abs(kat.lossyScale.y));
        float dx = alvo.x - kat.position.x;
        if (Mathf.Abs(dx) > 1f) kat.localScale = new Vector3(dx < 0f ? -1f : 1f, 1f, 1f);

        if (Time.unscaledTime - abriuEm > 0.3f && (Entrada.Voltar || Entrada.PausaApertou)) VoltarAoTitulo();
    }

    void MostrarInfo()
    {
        nomeFase.text = foco == 6 ? "Chefe final: Barão Gravatão" : "Fase " + foco + " · " + Fluxo.NomesFases[foco];
        bool temLacos = foco <= 5;
        grupoLacos.SetActive(temLacos);
        textoChefe.gameObject.SetActive(!temLacos);
        if (temLacos)
        {
            for (int i = 0; i < lacos.Length; i++)
                lacos[i].sprite = (Progresso.Lacos(foco) & (1 << i)) != 0 ? lacoCheio : lacoVazio;
            contagemLacos.text = Progresso.ContarLacos(foco) + "/3";
        }
    }

    /// <summary>Ligado ao clique de cada botão de fase (o número vem no Inspector).</summary>
    public void EntrarNaFase(int fase)
    {
        if (fase > Progresso.FaseLiberada) return;
        Fluxo.IrParaFase(fase);
    }

    public void VoltarAoTitulo() => Fluxo.Carregar(Fluxo.Titulo);
}
