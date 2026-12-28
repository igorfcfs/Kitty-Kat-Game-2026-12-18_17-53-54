using UnityEngine;

/// <summary>Créditos rolando, Kat dormindo e o aviso da Kat Dourada (15 laços). Depois volta ao mapa.</summary>
public class TelaCreditos : MonoBehaviour
{
    [Tooltip("Objeto com todas as linhas; ele sobe devagar.")]
    public RectTransform rolagem;
    public float velocidade = 60f;
    public GameObject katDourada;
    public float duracao = 32f;

    float inicio;
    Vector2 basePos;

    void Start()
    {
        Time.timeScale = 1f;
        inicio = Time.unscaledTime;
        basePos = rolagem.anchoredPosition;
        if (katDourada != null) katDourada.SetActive(false);
    }

    void Update()
    {
        float t = Time.unscaledTime - inicio;
        rolagem.anchoredPosition = basePos + Vector2.up * t * velocidade;
        if (katDourada != null && Progresso.KatDourada && t > 24f && !katDourada.activeSelf) katDourada.SetActive(true);
        if ((t > 4f && (Entrada.Confirmar || Entrada.PausaApertou || Entrada.TocouNaTela)) || t > duracao) VoltarAoMapa();
    }

    public void VoltarAoMapa()
    {
        Fluxo.FaseNoMapa = 6;
        Fluxo.Carregar(Fluxo.Mapa);
    }
}
