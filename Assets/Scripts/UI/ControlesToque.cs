using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Botões na tela do celular: setas e baixo com o polegar esquerdo; pular, soco e chute com o direito.
/// Lê a tela de toque direto (vários dedos ao mesmo tempo). O dedo esquerdo pode deslizar de uma seta para a
/// outra sem levantar; o direito fica preso ao botão em que encostou, para não socar sem querer.
/// Tamanho e lugar dos botões: edite os objetos filhos no prefab UI/HUD_Fase.
/// </summary>
[DefaultExecutionOrder(-200)] // antes da Kat, para o toque valer no mesmo quadro
public class ControlesToque : MonoBehaviour
{
    [Serializable]
    public class Botao
    {
        public RectTransform area;
        [NonSerialized] public bool segurado, antes, apertou;
    }

    [Tooltip("Objeto com todos os botões; some fora do jogo e quando se usa teclado ou controle.")]
    public CanvasGroup grupo;
    [Header("Polegar esquerdo")]
    public Botao esquerda = new Botao();
    public Botao direita = new Botao();
    public Botao baixo = new Botao();
    [Header("Polegar direito")]
    public Botao pular = new Botao();
    public Botao soco = new Botao();
    public Botao chute = new Botao();

    [Tooltip("Área que aceita o toque, em relação ao desenho (1,35 = 35% maior).")]
    public float folga = 1.35f;
    [Range(0f, 1f)] public float opacidade = 0.75f;

    readonly Dictionary<int, Botao> dedos = new Dictionary<int, Botao>();
    readonly List<int> sairam = new List<int>();
    Botao[] ladoEsquerdo, ladoDireito, todos;
    Canvas tela;

    void Awake()
    {
        ladoEsquerdo = new[] { esquerda, direita, baixo };
        ladoDireito = new[] { pular, soco, chute };
        todos = new[] { esquerda, direita, baixo, pular, soco, chute };
        tela = GetComponentInParent<Canvas>().rootCanvas;
    }

    void OnDisable() => Soltar();

    void Update()
    {
        var f = GerenteFase.I;
        bool ativo = Entrada.ModoToque && f != null && f.estado == GerenteFase.Estado.Jogando && !Dialogo.Aberto;
        if (grupo.gameObject.activeSelf != ativo) grupo.gameObject.SetActive(ativo);
        if (!ativo) { Soltar(); return; }
        grupo.alpha = opacidade;

        LerDedos();

        foreach (var b in todos)
        {
            b.apertou = b.segurado && !b.antes;
            b.antes = b.segurado;
            b.area.localScale = Vector3.one * Mathf.MoveTowards(b.area.localScale.x, b.segurado ? 0.88f : 1f, Time.unscaledDeltaTime * 2.5f);
        }
        float x = (direita.segurado ? 1f : 0f) - (esquerda.segurado ? 1f : 0f);
        Entrada.Toque(x, baixo.segurado, pular.segurado, pular.apertou, soco.apertou, chute.apertou);
    }

    void LerDedos()
    {
        foreach (var b in todos) b.segurado = false;
        var ts = Touchscreen.current;
        if (ts == null) { dedos.Clear(); return; }

        sairam.Clear();
        sairam.AddRange(dedos.Keys);
        foreach (var t in ts.touches)
        {
            bool encostou = t.press.wasPressedThisFrame; // um toque muito rápido pode começar e acabar no mesmo quadro
            if (!t.press.isPressed && !encostou) continue;
            int id = t.touchId.ReadValue();
            Vector2 p = t.position.ReadValue();
            dedos.TryGetValue(id, out var b);
            if (b == null && encostou) b = MaisPerto(p, todos);
            else if (b != null && Array.IndexOf(ladoEsquerdo, b) >= 0) b = MaisPerto(p, ladoEsquerdo, 1.8f) ?? b;
            if (b == null) continue; // dedo fora dos botões (ou no botão de pausa)
            dedos[id] = b;
            sairam.Remove(id);
            b.segurado = true;
        }
        foreach (int id in sairam) dedos.Remove(id);
    }

    /// <summary>O botão mais perto do dedo, se estiver ao alcance.</summary>
    Botao MaisPerto(Vector2 dedo, Botao[] lista, float multAlcance = 1f)
    {
        var cam = tela.renderMode == RenderMode.ScreenSpaceOverlay ? null : tela.worldCamera;
        Botao melhor = null;
        float menor = folga * multAlcance;
        foreach (var b in lista)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)b.area.parent, dedo, cam, out var local)) continue;
            float d = Vector2.Distance(local, b.area.localPosition) / (b.area.rect.width * 0.5f);
            if (d < menor) { menor = d; melhor = b; }
        }
        return melhor;
    }

    void Soltar()
    {
        dedos.Clear();
        if (todos != null)
            foreach (var b in todos)
            {
                b.segurado = b.antes = b.apertou = false;
                if (b.area != null) b.area.localScale = Vector3.one;
            }
        Entrada.Toque(0f, false, false, false, false, false);
    }
}
