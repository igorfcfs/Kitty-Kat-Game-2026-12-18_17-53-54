using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Ajudantes do gerador para montar interface uGUI no estilo do roteiro (seção 10): fonte Fredoka,
/// texto com contorno ameixa, painéis creme e botões com orelhinhas. Coordenadas numa tela 1920x1080.
/// </summary>
public static class UIK
{
    public const string ProvDir = "Assets/Sprites/Provisorio/";
    public static readonly Vector2 TopoEsq = new Vector2(0f, 1f), Topo = new Vector2(0.5f, 1f), TopoDir = new Vector2(1f, 1f);
    public static readonly Vector2 Esq = new Vector2(0f, 0.5f), Centro = new Vector2(0.5f, 0.5f), Dir = new Vector2(1f, 0.5f);
    public static readonly Vector2 BaixoEsq = new Vector2(0f, 0f), Baixo = new Vector2(0.5f, 0f), BaixoDir = new Vector2(1f, 0f);

    static Font fonte;
    public static Font Fonte
    {
        get
        {
            if (fonte == null) fonte = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Fredoka-SemiBold.ttf");
            return fonte;
        }
    }

    // ------------------------------------------------------------------ arte

    static KatArt arte;
    public static KatArt Arte
    {
        get
        {
            if (arte == null) arte = AssetDatabase.LoadAssetAtPath<KatArt>("Assets/Resources/KatArt.asset");
            return arte;
        }
    }

    /// <summary>Sprite da arte provisória pelo nome (ou estrela/coracao/grudinho do cenário antigo).</summary>
    public static Sprite S(string nome)
    {
        var a = Arte;
        if (a != null)
        {
            if (nome == "estrela" && a.estrela != null) return a.estrela;
            if (nome == "coracao" && a.coracao != null) return a.coracao;
            if (nome == "grudinho" && a.grudinho != null) return a.grudinho;
        }
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(ProvDir + nome + ".png");
        if (s == null) Debug.LogWarning("[Gerador] Sprite não encontrado: " + nome);
        return s;
    }

    public static Sprite Q(Sprite[] lista, int i) => lista == null || lista.Length == 0 ? null : lista[Mathf.Clamp(i, 0, lista.Length - 1)];

    // ------------------------------------------------------------------ objetos

    public static GameObject Novo(string nome, Transform pai)
    {
        var go = new GameObject(nome, typeof(RectTransform));
        go.layer = 5; // UI
        if (pai != null) go.transform.SetParent(pai, false);
        return go;
    }

    public static RectTransform Pos(GameObject go, Vector2 ancora, Vector2 pos, Vector2 tam, Vector2? pivo = null)
    {
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = ancora;
        rt.pivot = pivo ?? new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return rt;
    }

    public static RectTransform Esticar(GameObject go, float margem = 0f)
    {
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(margem, margem);
        rt.offsetMax = new Vector2(-margem, -margem);
        return rt;
    }

    public static Image Img(Transform pai, string nome, Sprite s, Vector2 ancora, Vector2 pos, Vector2 tam, bool aspecto = true, Color? cor = null)
    {
        var go = Novo(nome, pai);
        Pos(go, ancora, pos, tam);
        var img = go.AddComponent<Image>();
        img.sprite = s;
        img.preserveAspect = aspecto;
        img.raycastTarget = false;
        if (cor.HasValue) img.color = cor.Value;
        return img;
    }

    /// <summary>Imagem que cobre a tela inteira sem deformar (corta as sobras).</summary>
    public static Image Fundo(Transform pai, string nome, Sprite s, Color? cor = null)
    {
        var go = Novo(nome, pai);
        Esticar(go);
        var img = go.AddComponent<Image>();
        img.sprite = s;
        img.raycastTarget = false;
        if (cor.HasValue) img.color = cor.Value;
        if (s != null)
        {
            var f = go.AddComponent<AspectRatioFitter>();
            f.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            f.aspectRatio = s.rect.width / s.rect.height;
        }
        return img;
    }

    public static Image Cor(Transform pai, string nome, Color cor, bool bloqueiaCliques = false)
    {
        var go = Novo(nome, pai);
        Esticar(go);
        var img = go.AddComponent<Image>();
        img.color = cor;
        img.raycastTarget = bloqueiaCliques;
        return img;
    }

    public static Image Painel(Transform pai, string nome, Vector2 ancora, Vector2 pos, Vector2 tam)
    {
        var img = Img(pai, nome, S("ui_painel"), ancora, pos, tam, false);
        img.type = Image.Type.Sliced;
        img.raycastTarget = true; // não deixa clicar no que está atrás
        return img;
    }

    public static Text Txt(Transform pai, string nome, string texto, int tamanho, Color cor, Vector2 ancora, Vector2 pos, Vector2 tam,
        TextAnchor alinhamento = TextAnchor.MiddleCenter, float contorno = 4f, bool quebra = false)
    {
        var go = Novo(nome, pai);
        Pos(go, ancora, pos, tam);
        var t = go.AddComponent<Text>();
        t.font = Fonte;
        t.text = texto;
        t.fontSize = tamanho;
        t.color = cor;
        t.alignment = alinhamento;
        t.horizontalOverflow = quebra ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.supportRichText = false;
        if (contorno > 0f)
        {
            var o = go.AddComponent<Outline>();
            o.effectColor = global::Arte.Ameixa;
            o.effectDistance = new Vector2(contorno, -contorno);
        }
        return t;
    }

    /// <summary>Botão creme que cresce e ganha orelhinhas no foco (mouse, teclado ou controle).</summary>
    public static Button Botao(Transform pai, string nome, string rotulo, Vector2 ancora, Vector2 pos, Vector2 tam, int tamanhoTexto = 52)
    {
        var go = Novo(nome, pai);
        Pos(go, ancora, pos, tam);
        var img = go.AddComponent<Image>();
        img.sprite = S("ui_botao");
        img.type = Image.Type.Sliced;
        var b = go.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.SpriteSwap;
        var foco = S("ui_botao_foco");
        b.spriteState = new SpriteState { highlightedSprite = foco, selectedSprite = foco, pressedSprite = foco };

        var orelhas = Novo("Orelhas", go.transform);
        Esticar(orelhas);
        float o = Mathf.Min(tam.y * 0.55f, 70f);
        var e = Img(orelhas.transform, "Orelha esquerda", S("ui_orelha"), TopoEsq, new Vector2(tam.x * 0.1f + o * 0.5f, o * 0.2f), new Vector2(o, o));
        e.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        Img(orelhas.transform, "Orelha direita", S("ui_orelha"), TopoDir, new Vector2(-tam.x * 0.1f - o * 0.5f, o * 0.2f), new Vector2(o, o));
        orelhas.transform.SetAsFirstSibling();
        orelhas.SetActive(false);

        if (!string.IsNullOrEmpty(rotulo))
        {
            var t = Txt(go.transform, "Texto", rotulo, tamanhoTexto, Color.white, Centro, Vector2.zero, tam);
            Esticar(t.gameObject);
        }
        var bk = go.AddComponent<BotaoKat>();
        bk.orelhas = orelhas;
        return b;
    }

    public static void AoClicar(Button b, UnityAction acao)
    {
        UnityEditor.Events.UnityEventTools.AddPersistentListener(b.onClick, acao);
    }

    public static void AoClicar(Button b, UnityAction<int> acao, int valor)
    {
        UnityEditor.Events.UnityEventTools.AddIntPersistentListener(b.onClick, acao, valor);
    }

    public static void Ligar(UnityEvent ev, UnityAction acao) => UnityEditor.Events.UnityEventTools.AddPersistentListener(ev, acao);

    public static Slider Deslizante(Transform pai, string nome, Vector2 ancora, Vector2 pos, Vector2 tam)
    {
        var res = new DefaultControls.Resources { standard = S("ui_branco"), background = S("ui_branco"), knob = S("ui_coracao") };
        var go = DefaultControls.CreateSlider(res);
        go.name = nome;
        go.transform.SetParent(pai, false);
        Pos(go, ancora, pos, tam);
        var s = go.GetComponent<Slider>();
        s.minValue = 0f; s.maxValue = 1f;
        var fundo = go.transform.Find("Background").GetComponent<Image>();
        fundo.color = new Color(0.9f, 0.85f, 0.9f);
        var preench = go.transform.Find("Fill Area/Fill").GetComponent<Image>();
        preench.color = global::Arte.Rosa;
        var pega = go.transform.Find("Handle Slide Area/Handle").GetComponent<Image>();
        pega.preserveAspect = true;
        var pr = (RectTransform)pega.transform;
        pr.sizeDelta = new Vector2(tam.y * 1.6f, 0f);
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 5;
        go.AddComponent<BotaoSomFoco>();
        return s;
    }

    public static Toggle Caixinha(Transform pai, string nome, Vector2 ancora, Vector2 pos, float tam)
    {
        var res = new DefaultControls.Resources { standard = S("ui_retrato"), background = S("ui_retrato"), checkmark = S("pata") };
        var go = DefaultControls.CreateToggle(res);
        go.name = nome;
        go.transform.SetParent(pai, false);
        Pos(go, ancora, pos, new Vector2(tam, tam));
        var fundo = (RectTransform)go.transform.Find("Background");
        fundo.anchorMin = Vector2.zero; fundo.anchorMax = Vector2.one; fundo.offsetMin = fundo.offsetMax = Vector2.zero;
        var marca = (RectTransform)go.transform.Find("Background/Checkmark");
        marca.anchorMin = Vector2.zero; marca.anchorMax = Vector2.one; marca.offsetMin = new Vector2(10, 10); marca.offsetMax = new Vector2(-10, -10);
        marca.GetComponent<Image>().preserveAspect = true;
        var rot = go.transform.Find("Label");
        if (rot != null) Object.DestroyImmediate(rot.gameObject);
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 5;
        go.AddComponent<BotaoSomFoco>();
        return go.GetComponent<Toggle>();
    }

    // ------------------------------------------------------------------ canvas e eventos

    public static Canvas Canvas(string nome, Transform pai = null, int ordem = 0)
    {
        var go = new GameObject(nome, typeof(RectTransform));
        go.layer = 5;
        if (pai != null) go.transform.SetParent(pai, false);
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = ordem;
        var sc = go.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920f, 1080f);
        sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        sc.matchWidthOrHeight = 1f;
        go.AddComponent<GraphicRaycaster>();
        return c;
    }

    public static GameObject SistemaDeEventos()
    {
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>(); // ações padrão do Input System: mouse, teclado e controle
        return go;
    }
}
