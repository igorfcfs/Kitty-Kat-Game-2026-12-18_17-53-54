using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Desenha as conversas e as dicas da Vovó no Canvas (roteiro 10.4): painel creme, retrato que dá um
/// pulinho a cada fala, nome em rosa, texto letra por letra e a patinha piscando quando a fala acaba.
/// Clique na caixa (ou PULAR / Enter / soco) para avançar.
/// </summary>
public class CaixaDialogo : MonoBehaviour
{
    [Header("Conversa")]
    public GameObject caixa;
    public RectTransform moldura;
    public Image retrato;
    public Text nome;
    public Text texto;
    public GameObject pata;

    [Header("Dica da Vovó")]
    public CanvasGroup dica;
    public Image dicaRetrato;
    public Text dicaNome;
    public Text dicaTexto;

    Vector2 molduraBase, dicaBase, caixaBase;
    Fala ultimaFala;

    void Awake()
    {
        if (moldura != null) molduraBase = moldura.anchoredPosition;
        if (caixa != null) caixaBase = ((RectTransform)caixa.transform).anchoredPosition;
        if (dica != null) dicaBase = ((RectTransform)dica.transform).anchoredPosition;
    }

    /// <summary>Ligado ao botão invisível que cobre a caixa.</summary>
    public void Avancar() => Dialogo.Avancar();

    /// <summary>
    /// Com a câmera parada (luta de chefe) o chão fica no pé da tela: a caixa sobe para baixo da barra
    /// de vida, senão cobriria a Kat e o chefe. Nas fases normais fica embaixo, onde está na cena.
    /// </summary>
    void Posicionar()
    {
        var rt = (RectTransform)caixa.transform;
        var tela = rt.parent as RectTransform;
        bool emCima = CameraKat.I != null && CameraKat.I.fixa && tela != null;
        rt.anchoredPosition = emCima ? new Vector2(caixaBase.x, tela.rect.height - 210f - rt.rect.height * 0.5f) : caixaBase;
    }

    void Update()
    {
        Dialogo.Atualizar();
        float agora = Time.unscaledTime;

        var f = Dialogo.FalaAtual;
        if (caixa.activeSelf != (f != null)) caixa.SetActive(f != null);
        if (f != null)
        {
            if (f != ultimaFala)
            {
                ultimaFala = f;
                Posicionar();
                var s = Dialogo.Retrato(f.quem, f.expressao);
                retrato.sprite = s;
                retrato.enabled = s != null;
                retrato.preserveAspect = true;
                retrato.rectTransform.localScale = new Vector3(f.quem == "Kat" ? -1f : 1f, 1f, 1f);
                nome.text = f.quem + (string.IsNullOrEmpty(f.expressao) ? "" : "  (" + f.expressao + ")");
            }
            texto.text = f.texto.Substring(0, Dialogo.LetrasVisiveis);
            float pulo = Mathf.Sin(Mathf.Clamp01((agora - Dialogo.TrocouEm) / 0.25f) * Mathf.PI) * 18f;
            if (moldura != null) moldura.anchoredPosition = molduraBase + Vector2.up * pulo;
            if (pata != null) pata.SetActive(Dialogo.FalaCompleta && Mathf.Repeat(agora * 2f, 1f) < 0.6f);
        }
        else ultimaFala = null;

        // dica: canto inferior direito, some sozinha (fica escondida enquanto há conversa)
        if (dica != null)
        {
            bool mostra = f == null && agora < Dialogo.DicaAte && !string.IsNullOrEmpty(Dialogo.DicaTexto);
            if (dica.gameObject.activeSelf != mostra) dica.gameObject.SetActive(mostra);
            if (mostra)
            {
                float k = Mathf.Clamp01((agora - Dialogo.DicaDesde) / 0.2f) * Mathf.Clamp01((Dialogo.DicaAte - agora) / 0.3f);
                dica.alpha = k;
                ((RectTransform)dica.transform).anchoredPosition = dicaBase + Vector2.down * (1f - k) * 60f;
                if (dicaNome.text != Dialogo.DicaQuem)
                {
                    dicaNome.text = Dialogo.DicaQuem;
                    var s = Dialogo.Retrato(Dialogo.DicaQuem, "");
                    dicaRetrato.sprite = s;
                    dicaRetrato.enabled = s != null;
                }
                dicaTexto.text = Dialogo.DicaTexto;
            }
        }
    }
}
