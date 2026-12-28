using UnityEngine;

/// <summary>
/// Afasta este objeto do recorte da câmera e dos cantos arredondados do celular (Screen.safeArea).
/// Esticado na tela inteira: encolhe as margens. Preso num canto: anda para dentro. Em telas sem recorte não faz nada.
/// </summary>
public class AreaSegura : MonoBehaviour
{
    RectTransform rt;
    Canvas tela;
    Vector2 baseMin, baseMax;
    Rect ultima = new Rect(-1f, -1f, -1f, -1f);
    float ultimaEscala;

    void Awake()
    {
        rt = (RectTransform)transform;
        tela = GetComponentInParent<Canvas>().rootCanvas;
        baseMin = rt.offsetMin;
        baseMax = rt.offsetMax;
    }

    void LateUpdate()
    {
        if (tela.scaleFactor <= 0f || (Screen.safeArea == ultima && tela.scaleFactor == ultimaEscala)) return;
        ultima = Screen.safeArea;
        ultimaEscala = tela.scaleFactor;
        Aplicar(ultima, new Vector2(Screen.width, Screen.height));
    }

    /// <summary>s e tamanho em pixels da tela.</summary>
    public void Aplicar(Rect s, Vector2 tamanho)
    {
        float escala = tela.scaleFactor;
        float esq = Mathf.Max(0f, s.xMin) / escala, dir = Mathf.Max(0f, tamanho.x - s.xMax) / escala;
        float baixo = Mathf.Max(0f, s.yMin) / escala, cima = Mathf.Max(0f, tamanho.y - s.yMax) / escala;

        // cada borda presa a um lado da tela recua o tamanho do recorte daquele lado
        rt.offsetMin = baseMin + new Vector2(Recuo(rt.anchorMin.x, esq, dir), Recuo(rt.anchorMin.y, baixo, cima));
        rt.offsetMax = baseMax + new Vector2(Recuo(rt.anchorMax.x, esq, dir), Recuo(rt.anchorMax.y, baixo, cima));
    }

    static float Recuo(float ancora, float inicio, float fim) => ancora <= 0f ? inicio : ancora >= 1f ? -fim : 0f;
}
