using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Interface da fase (roteiro 10.4): HUD (corações, estrelas, Laços Dourados, barra do chefe, nome da fase)
/// e as telas de Pausa, "Soneca!" e Resultado. Tudo são objetos do Canvas; este script só liga e anima.
/// </summary>
public class UIFase : MonoBehaviour
{
    [Header("HUD")]
    public Image[] coracoes;
    public Sprite coracaoCheio, coracaoVazio;
    [Tooltip("Placa atrás dos corações: a largura acompanha a vida máxima.")]
    public RectTransform placaCoracoes;
    public float placaMargem = 150f, placaPorCoracao = 72f;
    public Image iconeEstrela;
    public Text textoEstrelas;
    public GameObject grupoLacos;
    public Image[] lacos;
    public Sprite lacoCheio, lacoVazio;
    public Text tituloFase;

    [Header("Chefe")]
    public GameObject barraChefe;
    public Text nomeChefe;
    public Image vidaChefe;

    [Header("Pausa")]
    public GameObject painelPausa;
    public Button botaoContinuar;
    public Button botaoOpcoes;
    public PainelOpcoes opcoes;

    [Header("Soneca")]
    public GameObject painelSoneca;

    [Header("Resultado")]
    public GameObject painelResultado;
    public Text resultadoTitulo;
    public Text resultadoNome;
    public Text resultadoEstrelas;
    public Image[] resultadoLacos;
    public Text resultadoContagem;
    public RectTransform carimbo;
    public GameObject avisoContinuar;
    public Button botaoResultado;

    float tituloDesde = -10f;
    float resultadoDesde;
    bool carimbou;

    public bool OpcoesAbertas => opcoes != null && opcoes.gameObject.activeSelf;
    GerenteFase Fase => GerenteFase.I;

    void Awake()
    {
        if (opcoes != null && opcoes.verPrologo != null) opcoes.verPrologo.gameObject.SetActive(false);
    }

    public void MostrarTitulo(string texto)
    {
        tituloFase.text = texto;
        tituloDesde = Time.unscaledTime;
    }

    public void MostrarPausa(bool sim)
    {
        if (painelPausa.activeSelf == sim) return;
        painelPausa.SetActive(sim);
        if (!sim && opcoes != null) opcoes.gameObject.SetActive(false);
        if (sim) Selecionar(botaoContinuar);
    }

    public void MostrarSoneca(bool sim) { if (painelSoneca.activeSelf != sim) painelSoneca.SetActive(sim); }

    public void MostrarResultado(bool sim)
    {
        if (painelResultado.activeSelf == sim) return;
        painelResultado.SetActive(sim);
        if (!sim) return;
        resultadoDesde = Time.unscaledTime;
        carimbou = false;
        int n = Fase != null ? Fase.numero : 1;
        resultadoTitulo.text = n == 6 ? "Barão vencido!" : "Fase completa!";
        resultadoNome.text = Fluxo.NomesFases[Mathf.Clamp(n, 1, 6)];
        carimbo.gameObject.SetActive(false);
        avisoContinuar.SetActive(false);
        Selecionar(botaoResultado);
    }

    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(s.gameObject);
    }

    // ---- botões (ligados no Inspector)
    public void BotaoPausa() => Fase?.Pausar();
    public void BotaoContinuar() => Fase?.Retomar();
    public void BotaoVoltarAoMapa() => Fase?.VoltarAoMapa();
    public void BotaoProximo() => Fase?.Continuar();

    public void BotaoOpcoes()
    {
        if (opcoes == null) return;
        opcoes.gameObject.SetActive(true);
    }

    /// <summary>Opções fechadas: volta o foco para o menu de pausa.</summary>
    public void OpcoesFechadas() => Selecionar(botaoOpcoes);

    void Update()
    {
        var f = Fase;
        var kat = f != null ? f.Kat : null;
        float agora = Time.unscaledTime;

        // corações (o último pulsa)
        if (kat != null)
        {
            if (placaCoracoes != null)
                placaCoracoes.sizeDelta = new Vector2(placaMargem + placaPorCoracao * Mathf.Min(kat.VidaMaxima, coracoes.Length), placaCoracoes.sizeDelta.y);
            for (int i = 0; i < coracoes.Length; i++)
            {
                bool existe = i < kat.VidaMaxima;
                if (coracoes[i].gameObject.activeSelf != existe) coracoes[i].gameObject.SetActive(existe);
                if (!existe) continue;
                bool cheio = i < kat.Vida;
                coracoes[i].sprite = cheio ? coracaoCheio : coracaoVazio;
                float s = cheio && kat.Vida == 1 ? 1f + Mathf.Abs(Mathf.Sin(agora * 5f)) * 0.18f : 1f;
                coracoes[i].rectTransform.localScale = Vector3.one * s;
            }
        }

        // estrelas (o número dá um pulinho a cada coleta)
        if (f != null)
        {
            float pulo = Mathf.Clamp01(1f - (agora - f.EstrelaEm) / 0.25f);
            iconeEstrela.rectTransform.localScale = Vector3.one * (1f + pulo * 0.2f);
            textoEstrelas.text = "x " + f.Estrelas.ToString("000");
            textoEstrelas.rectTransform.localScale = Vector3.one * (1f + pulo * 0.18f);

            // laços dourados
            bool temLacos = f.numero <= 5;
            if (grupoLacos.activeSelf != temLacos) grupoLacos.SetActive(temLacos);
            if (temLacos)
            {
                int salvos = Progresso.Lacos(f.numero) | f.LacosNaFase;
                for (int i = 0; i < lacos.Length; i++)
                {
                    bool tem = (salvos & (1 << i)) != 0;
                    lacos[i].sprite = tem ? lacoCheio : lacoVazio;
                    lacos[i].rectTransform.localScale = Vector3.one * (tem ? 1.1f + Mathf.Sin(agora * 4f + i) * 0.05f : 1f);
                }
            }
        }

        // barra do chefe
        var chefe = Chefe.Atual;
        bool mostraChefe = chefe != null && chefe.Lutando && chefe.VidaMaxima > 0;
        if (barraChefe.activeSelf != mostraChefe) barraChefe.SetActive(mostraChefe);
        if (mostraChefe)
        {
            nomeChefe.text = chefe.nome;
            vidaChefe.fillAmount = chefe.Vida / (float)chefe.VidaMaxima;
        }

        // nome da fase
        float t = agora - tituloDesde;
        bool mostraTitulo = t < 3f;
        if (tituloFase.gameObject.activeSelf != mostraTitulo) tituloFase.gameObject.SetActive(mostraTitulo);
        if (mostraTitulo)
        {
            float a = Mathf.Clamp01(t / 0.3f) * Mathf.Clamp01((3f - t) / 0.5f);
            var c = tituloFase.color; c.a = a; tituloFase.color = c;
            tituloFase.rectTransform.localScale = Vector3.one * (1f + (1f - Mathf.Clamp01(t / 0.3f)) * 0.3f);
        }

        if (painelResultado.activeSelf) AnimarResultado(f);
    }

    void AnimarResultado(GerenteFase f)
    {
        if (f == null) return;
        float t = Time.unscaledTime - resultadoDesde;
        int mostra = Mathf.Min(f.Estrelas, (int)(t * 40f));
        resultadoEstrelas.text = "x " + mostra.ToString("000") + (f.EstrelasNaFase > 0 ? "   (" + f.EstrelasNaFase + " na fase)" : "");
        bool temLacos = f.numero <= 5;
        for (int i = 0; i < resultadoLacos.Length; i++)
        {
            bool tem = (Progresso.Lacos(f.numero) & (1 << i)) != 0;
            bool aparece = temLacos && t > 0.6f + i * 0.25f;
            resultadoLacos[i].gameObject.SetActive(aparece);
            resultadoLacos[i].sprite = tem ? lacoCheio : lacoVazio;
        }
        resultadoContagem.gameObject.SetActive(temLacos);
        resultadoContagem.text = Progresso.ContarLacos(f.numero) + "/3";

        // carimbo "FOFURA APROVADA!" (paródia dos carimbos do vilão)
        if (t > 1.3f)
        {
            carimbo.gameObject.SetActive(true);
            float k = Mathf.Clamp01((t - 1.3f) / 0.15f);
            carimbo.localScale = Vector3.one * Mathf.Lerp(2.2f, 1f, k);
            var g = carimbo.GetComponent<CanvasGroup>();
            if (g != null) g.alpha = k;
            if (k >= 1f && !carimbou) { carimbou = true; Som.Tocar("carimbo"); CameraKat.Tremer(0.1f, 0.1f); }
        }
        avisoContinuar.SetActive(t > 1.8f && Mathf.Repeat(Time.unscaledTime * 2f, 1f) < 0.7f);
    }
}
