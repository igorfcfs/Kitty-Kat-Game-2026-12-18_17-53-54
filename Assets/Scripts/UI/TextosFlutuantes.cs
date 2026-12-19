using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mostra no Canvas os textos que surgem no mundo ("Boing!", "Coração extra!", avisos) criados por
/// <see cref="Efeitos.Texto"/>. Usa uma pequena reserva de Texts (filhos deste objeto).
/// </summary>
public class TextosFlutuantes : MonoBehaviour
{
    public Font fonte;
    public Color contorno = new Color(0.23f, 0.12f, 0.29f);

    readonly List<Text> reserva = new List<Text>();
    RectTransform area;

    void Awake() { area = (RectTransform)transform; }

    Text Pegar(int i)
    {
        while (reserva.Count <= i)
        {
            var go = new GameObject("Texto flutuante", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var t = go.AddComponent<Text>();
            t.font = fonte;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var o = go.AddComponent<Outline>();
            o.effectColor = contorno;
            o.effectDistance = new Vector2(4f, -4f);
            ((RectTransform)go.transform).sizeDelta = new Vector2(900f, 120f);
            reserva.Add(t);
        }
        return reserva[i];
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        int usados = 0;
        var lista = Efeitos.Textos;
        for (int i = lista.Count - 1; i >= 0; i--)
        {
            var t = lista[i];
            float k = (Time.time - t.nasceu) / t.dura;
            if (k >= 1f || string.IsNullOrEmpty(t.texto)) { lista.RemoveAt(i); continue; }
            if (cam == null) continue;
            var s = cam.WorldToScreenPoint(t.pos + Vector3.up * k * 0.8f);
            if (s.z < 0f) continue;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, s, null, out var local)) continue;
            var txt = Pegar(usados++);
            txt.gameObject.SetActive(true);
            ((RectTransform)txt.transform).anchoredPosition = local;
            float pulo = k < 0.15f ? 1f + (0.15f - k) * 3f : 1f;
            txt.fontSize = Mathf.RoundToInt(t.tamanho * pulo);
            txt.text = t.texto;
            float a = 1f - Mathf.Max(0f, k - 0.7f) / 0.3f;
            txt.color = new Color(t.cor.r, t.cor.g, t.cor.b, a);
        }
        for (int i = usados; i < reserva.Count; i++)
            if (reserva[i].gameObject.activeSelf) reserva[i].gameObject.SetActive(false);
    }
}
