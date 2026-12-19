using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pequenas animações de interface que rodam mesmo com o jogo pausado: troca de quadros (Kat andando no
/// mapa, Kat parada no título), flutuar, girar e pulsar.
/// </summary>
[RequireComponent(typeof(Image))]
public class AnimarImagem : MonoBehaviour
{
    public Sprite[] quadros;
    public float fps = 6f;
    [Tooltip("Animação extra que toca de tempos em tempos (ex.: Kat acenando com a Cartela de Amor).")]
    public Sprite[] quadrosExtra;
    public float extraACada;
    public float extraDuracao = 1f;
    public float extraFps = 8f;
    [Tooltip("Pixels para cima e para baixo.")]
    public float flutuar;
    public float velocidadeFlutuar = 2f;
    [Tooltip("Graus por segundo.")]
    public float girar;
    [Tooltip("0,05 = cresce 5%.")]
    public float pulsar;
    public float velocidadePulsar = 4f;

    Image img;
    RectTransform rt;
    Vector2 basePos;
    Vector3 baseEscala;
    float fase;

    void Awake()
    {
        img = GetComponent<Image>();
        rt = (RectTransform)transform;
        basePos = rt.anchoredPosition;
        baseEscala = rt.localScale;
        fase = Random.value * 10f;
    }

    /// <summary>Muda a posição base (o flutuar continua em volta dela).</summary>
    public void DefinirPosicao(Vector2 p) => basePos = p;

    void Update()
    {
        float t = Time.unscaledTime;
        if (quadros != null && quadros.Length > 0)
        {
            Sprite s;
            float ciclo = extraACada > 0f ? Mathf.Repeat(t, extraACada) : 0f;
            if (quadrosExtra != null && quadrosExtra.Length > 0 && extraACada > 0f && ciclo > extraACada - extraDuracao)
                s = quadrosExtra[(int)((ciclo - (extraACada - extraDuracao)) * extraFps) % quadrosExtra.Length];
            else
                s = quadros[(int)(t * fps) % quadros.Length];
            if (s != null && img.sprite != s) img.sprite = s;
        }
        if (flutuar != 0f) rt.anchoredPosition = basePos + Vector2.up * Mathf.Sin(t * velocidadeFlutuar + fase) * flutuar;
        if (girar != 0f) rt.localRotation = Quaternion.Euler(0f, 0f, t * girar);
        if (pulsar != 0f) rt.localScale = baseEscala * (1f + Mathf.Sin(t * velocidadePulsar + fase) * pulsar);
    }
}
