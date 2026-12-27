using System;
using UnityEngine;

/// <summary>
/// Anima os quadros de um inimigo (andar, bater asas) sem Animator. Cada conjunto liga o sprite parado aos
/// quadros de movimento: quando o script do inimigo troca o sprite (capacete, tonto...), o conjunto muda junto.
/// Sprites que não estão em nenhum conjunto (ninja envergonhado, olhos...) ficam como estão.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(50)]
public class AnimarSprite : MonoBehaviour
{
    [Serializable]
    public class Conjunto
    {
        [Tooltip("Sprite usado parado e pelo script do inimigo.")]
        public Sprite parado;
        public Sprite[] quadros;
        public float fps = 8f;
        [Tooltip("Anima mesmo sem sair do lugar (pombo voando, estrelinhas do cão tonto).")]
        public bool sempre;
    }

    public Conjunto[] conjuntos;
    [Tooltip("Velocidade (unidades por segundo) a partir da qual conta como movimento.")]
    public float velocidadeMinima = 0.2f;

    SpriteRenderer sr;
    Conjunto atual;
    Vector3 posAnterior;
    float tempo, movendoAte;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        posAnterior = transform.position;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f || conjuntos == null) return;
        float vel = (transform.position - posAnterior).magnitude / dt;
        posAnterior = transform.position;
        if (vel > velocidadeMinima) movendoAte = Time.time + 0.1f;

        var c = Procurar(sr.sprite);
        if (c != atual) { atual = c; tempo = 0f; }
        if (c == null || c.quadros == null || c.quadros.Length == 0) return;

        if (c.sempre || Time.time < movendoAte)
        {
            tempo += dt;
            var q = c.quadros[(int)(tempo * c.fps) % c.quadros.Length];
            if (q != null) sr.sprite = q;
        }
        else if (c.parado != null) sr.sprite = c.parado;
    }

    Conjunto Procurar(Sprite s)
    {
        if (s == null) return null;
        if (atual != null && Contem(atual, s)) return atual;
        foreach (var c in conjuntos) if (Contem(c, s)) return c;
        return null;
    }

    static bool Contem(Conjunto c, Sprite s) => c.parado == s || (c.quadros != null && Array.IndexOf(c.quadros, s) >= 0);
}
