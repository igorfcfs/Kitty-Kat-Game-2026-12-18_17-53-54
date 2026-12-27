using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tudo em que a Kat pode pisar: chão, blocos, plataformas flutuantes (fixas, viajantes, que caem,
/// que quicam, de mão única), esteiras e elevadores. A colisão é feita por retângulos (AABB),
/// sem física da Unity, para o pulo ficar preciso e previsível.
/// A posição do objeto é o CENTRO do retângulo.
/// </summary>
[DefaultExecutionOrder(-50)]
public class Solido : MonoBehaviour
{
    public enum Tipo { Solido, MaoUnica }

    public static readonly List<Solido> Todos = new List<Solido>();

    public Tipo tipo = Tipo.Solido;
    public Vector2 tamanho = Vector2.one;
    [Tooltip("Quanto o desenho passa da área de colisão: X = para cima (grama), Y = para baixo.")]
    public Vector2 folgaDesenho;

    [Header("Comportamentos")]
    [Tooltip("Quica a Kat (marshmallow, cogumelo). 0 = não quica. 1.22 ≈ 1,5x a altura do pulo.")]
    public float mola;
    [Tooltip("Velocidade da esteira (positivo = direita).")]
    public float esteira;
    [Tooltip("Desmancha depois que a Kat pisa (nuvem cinza, telha solta).")]
    public bool cai;
    [Tooltip("Sobe enquanto a Kat está em cima.")]
    public bool elevador;
    public float alturaElevador = 6f;

    [Header("Movimento (nuvem viajante, varal, folha de impressora)")]
    public Vector2 deslocamento;
    public float periodo = 4f;
    [Tooltip("Folha de impressora: anda só para um lado e reaparece no começo.")]
    public bool emLoop;

    public bool Ativo { get; private set; } = true;
    /// <summary>Quanto andou neste quadro (a Kat anda junto).</summary>
    public Vector2 Delta { get; private set; }

    public Rect Area
    {
        get
        {
            var p = (Vector2)transform.position;
            return new Rect(p - tamanho * 0.5f, tamanho);
        }
    }

    public float Topo => transform.position.y + tamanho.y * 0.5f;

    Vector3 origem;
    float fase;
    SpriteRenderer sr;
    Coroutine desmanchando;
    float pisadoAte;
    float elevacao;
    float tempoMov;

    void Awake()
    {
        origem = transform.position;
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void OnEnable() { Todos.Add(this); }
    void OnDisable() { Todos.Remove(this); }

    void Update()
    {
        var antes = transform.position;
        var alvo = origem;

        if (deslocamento != Vector2.zero && periodo > 0f)
        {
            tempoMov += Time.deltaTime;
            float k = emLoop ? Mathf.Repeat(tempoMov / periodo, 1f)
                             : (1f - Mathf.Cos(tempoMov / periodo * 2f * Mathf.PI)) * 0.5f;
            alvo += (Vector3)(deslocamento * k);
        }

        if (elevador)
        {
            bool emCima = Time.time < pisadoAte;
            float vel = emCima ? 2.2f : -3f;
            elevacao = Mathf.Clamp(elevacao + vel * Time.deltaTime, 0f, alturaElevador);
            alvo += Vector3.up * elevacao;
        }

        transform.position = alvo;
        Delta = transform.position - antes;
        // Folha que reinicia o loop não "teleporta" a Kat junto.
        if (emLoop && Delta.magnitude > 1f) Delta = Vector2.zero;
    }

    /// <summary>A Kat chama isso a cada quadro em que está em cima.</summary>
    public void Pisado()
    {
        pisadoAte = Time.time + 0.25f;
        if (cai && desmanchando == null && Ativo)
            desmanchando = StartCoroutine(Desmanchar());
    }

    IEnumerator Desmanchar()
    {
        // 0,6 s até tremer; desmancha em 1,2 s; volta depois de 3 s (roteiro 6.3).
        var visual = sr != null ? sr.transform : transform;
        var basePos = visual.localPosition;
        float t = 0f;
        while (t < 1.2f)
        {
            t += Time.deltaTime;
            if (t > 0.6f) visual.localPosition = basePos + (Vector3)Random.insideUnitCircle * 0.06f;
            yield return null;
        }
        visual.localPosition = basePos;
        Ativo = false;
        Efeitos.Poeira(transform.position, 1.2f);
        if (sr != null) sr.enabled = false;
        yield return new WaitForSeconds(3f);
        Restaurar();
    }

    public void Restaurar()
    {
        if (desmanchando != null) StopCoroutine(desmanchando);
        desmanchando = null;
        Ativo = true;
        if (sr != null)
        {
            sr.enabled = true;
            sr.color = Color.white;
        }
    }

    public void Desativar()
    {
        Ativo = false;
        if (sr != null) sr.enabled = false;
    }

    public static void RestaurarTodos()
    {
        foreach (var s in Todos)
            if (s.cai) s.Restaurar();
    }

#if UNITY_EDITOR
    /// <summary>Mudou o tamanho no Inspector: o desenho (filho "Visual", modo Sliced/Tiled) acompanha.</summary>
    void OnValidate()
    {
        // o Unity não deixa mudar o tamanho do desenho dentro do OnValidate: faz logo em seguida
        if (Application.isPlaying) return;
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null || Application.isPlaying) return;
            var v = GetComponentInChildren<SpriteRenderer>(true);
            if (v != null && v.drawMode != SpriteDrawMode.Simple && v.transform.localScale == Vector3.one) AjustarDesenho(v);
        };
    }

    public void AjustarDesenho(SpriteRenderer v)
    {
        // só escreve o que mudou, para não marcar a cena como alterada à toa
        var t = new Vector2(tamanho.x, Mathf.Max(0.05f, tamanho.y + folgaDesenho.x + folgaDesenho.y));
        if (v.size != t) v.size = t;
        var p = v.transform.localPosition;
        p.y = (folgaDesenho.x - folgaDesenho.y) * 0.5f;
        if (v.transform.localPosition != p) v.transform.localPosition = p;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 1f, 0.5f, 0.9f);
        Gizmos.DrawWireCube(transform.position, tamanho);
        if (deslocamento != Vector2.zero)
        {
            Gizmos.color = new Color(0.3f, 0.7f, 1f, 0.9f);
            Gizmos.DrawWireCube(transform.position + (Vector3)deslocamento, tamanho);
        }
    }
#endif
}
