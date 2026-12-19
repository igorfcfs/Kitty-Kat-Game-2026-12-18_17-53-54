using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base de todos os inimigos: vida, pisão (roteiro 8.4), soco/chute, dano por contato, derrota fofa
/// (achata e some, ou fumacinha para os ninjas) e volta ao estado inicial quando a Kat acorda da soneca.
/// A posição do objeto é a base (pés) do inimigo; <see cref="tamanho"/> é a caixa de colisão.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public abstract class Inimigo : MonoBehaviour
{
    public static readonly List<Inimigo> Todos = new List<Inimigo>();

    public int vidaMaxima = 1;
    public Vector2 tamanho = new Vector2(0.9f, 0.8f);
    [Tooltip("Pisar derrota (ou atordoa, se a subclasse mudar).")]
    public bool pisavel = true;
    public bool aceitaSoco = true;
    public bool aceitaChute = true;
    public bool causaDanoAoEncostar = true;
    [Tooltip("Patrulha (limites em x).")]
    public float esquerda = -3f, direita = 3f;
    [Tooltip("O desenho original olha para a direita?")]
    public bool desenhoOlhaDireita = true;
    public bool ehNinja;

    public int Vida { get; protected set; }
    public bool Derrotado { get; protected set; }
    public Rect Area => new Rect(transform.position.x - tamanho.x * 0.5f, transform.position.y, tamanho.x, tamanho.y);

    protected KatController kat;
    protected SpriteRenderer sr;
    protected Vector3 posInicial;
    protected Vector3 escalaBase;
    protected Sprite spriteBase;
    protected float atordoadoAte;
    protected float direcao = -1f;
    int ultimoGolpe = -1;
    Coroutine piscando;

    protected virtual void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        posInicial = transform.position;
        escalaBase = transform.localScale;
        spriteBase = sr.sprite;
        Vida = vidaMaxima;
    }

    protected virtual void OnEnable() { Todos.Add(this); }
    protected virtual void OnDisable() { Todos.Remove(this); }

    protected virtual void Start()
    {
        kat = FindAnyObjectByType<KatController>();
    }

    /// <summary>Só age quando está perto da câmera (nada ataca de fora da tela).</summary>
    protected bool PertoDaCamera()
    {
        var cam = Camera.main;
        if (cam == null) return true;
        var d = transform.position - cam.transform.position;
        return Mathf.Abs(d.x) < cam.orthographicSize * cam.aspect + 3f && Mathf.Abs(d.y) < cam.orthographicSize + 4f;
    }

    protected virtual void Update()
    {
        if (Derrotado) return;
        if (kat == null) kat = FindAnyObjectByType<KatController>();
        if (!PertoDaCamera()) return;
        Comportamento();
        if (kat != null && !kat.Morta) ChecarKat();
    }

    protected abstract void Comportamento();

    protected virtual void ChecarKat()
    {
        var area = Area;
        if (kat.GolpeAtivo && kat.GolpeId != ultimoGolpe && kat.AreaGolpe.Overlaps(area))
        {
            ultimoGolpe = kat.GolpeId;
            bool chute = kat.TipoGolpe == KatController.Golpe.Chute;
            if ((chute && aceitaChute) || (!chute && aceitaSoco))
            {
                if (chute) kat.QuicarDoChute();
                LevarGolpe(kat.DanoGolpe, chute);
            }
            else
            {
                Bloqueou();
            }
            return;
        }

        if (!kat.Area.Overlaps(area)) return;

        bool porCima = kat.Vel.y < 0f && kat.Pos.y > area.yMin + area.height * 0.45f;
        if (porCima && pisavel)
        {
            kat.Quicar();
            Pisado();
            return;
        }
        if (causaDanoAoEncostar && Time.time >= atordoadoAte)
            kat.ReceberDano(1, transform.position.x);
    }

    /// <summary>Pisão. Padrão: 1 de dano e achata.</summary>
    protected virtual void Pisado()
    {
        Dano(1);
    }

    protected virtual void LevarGolpe(int dano, bool chute)
    {
        Som.Tocar("pa", 0.9f);
        Efeitos.Estrelinhas(Area.center, 3);
        Dano(dano);
    }

    protected virtual void Bloqueou()
    {
        Efeitos.Texto(Area.center + Vector2.up, "Hmpf!", Color.white, 34f, 0.6f);
        Som.Tocar("tsc", 0.7f);
    }

    protected void Dano(int d)
    {
        Vida -= d;
        atordoadoAte = Time.time + 0.5f;
        if (Vida <= 0)
        {
            Derrotar();
            return;
        }
        if (piscando != null) StopCoroutine(piscando);
        piscando = StartCoroutine(Piscar());
    }

    IEnumerator Piscar()
    {
        float t = 0f;
        float lado = kat != null && kat.Pos.x > transform.position.x ? -1f : 1f;
        var inicio = transform.position;
        var fim = inicio + Vector3.right * lado * 0.6f;
        fim.x = Mathf.Clamp(fim.x, esquerda, direita);
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(inicio, fim, t / 0.25f);
            sr.color = Color.Lerp(new Color(1f, 0.45f, 0.5f), Color.white, t / 0.25f);
            yield return null;
        }
        sr.color = Color.white;
    }

    protected virtual void Derrotar()
    {
        Derrotado = true;
        StopAllCoroutines();
        GerenteFase.I?.GanharEstrelas(1);
        StartCoroutine(ehNinja ? FugaNinja() : Achatar());
    }

    IEnumerator Achatar()
    {
        // Inimigo achatado (escala Y 0,3) por 0,2 s e some (roteiro 8.4).
        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            float k = t / 0.35f;
            transform.localScale = new Vector3(escalaBase.x * (1f + 0.4f * k), escalaBase.y * Mathf.Lerp(1f, 0.3f, Mathf.Min(1f, k * 3f)), escalaBase.z);
            sr.color = new Color(1f, 1f, 1f, 1f - Mathf.Max(0f, k - 0.5f) * 2f);
            yield return null;
        }
        sr.enabled = false;
    }

    IEnumerator FugaNinja()
    {
        // Ninja não some de forma violenta: fumacinha, senta com gota de vergonha e foge pulando (7.2).
        Efeitos.Fumaca(Area.center);
        sr.sprite = Arte.S("ninja_vergonha");
        sr.color = Color.white;
        yield return new WaitForSeconds(0.7f);
        float t = 0f;
        var inicio = transform.position;
        float lado = kat != null && kat.Pos.x > inicio.x ? -1f : 1f;
        while (t < 0.8f)
        {
            t += Time.deltaTime;
            transform.position = inicio + new Vector3(lado * t * 6f, Mathf.Sin(t / 0.8f * Mathf.PI) * 2.5f, 0f);
            sr.color = new Color(1f, 1f, 1f, 1f - t / 0.8f);
            yield return null;
        }
        sr.enabled = false;
    }

    /// <summary>Volta ao começo (quando a Kat acorda da soneca no checkpoint).</summary>
    public virtual void Reiniciar()
    {
        StopAllCoroutines();
        piscando = null;
        Derrotado = false;
        Vida = vidaMaxima;
        atordoadoAte = Time.time + 1f;
        transform.position = posInicial;
        transform.localScale = escalaBase;
        transform.rotation = Quaternion.identity;
        sr.enabled = true;
        sr.color = Color.white;
        sr.sprite = spriteBase;
    }

    // ---- ajudas para as subclasses

    protected void Patrulhar(float velocidade)
    {
        var p = transform.position;
        p.x += direcao * velocidade * Time.deltaTime;
        if (p.x <= esquerda) { p.x = esquerda; direcao = 1f; }
        if (p.x >= direita) { p.x = direita; direcao = -1f; }
        transform.position = p;
        Virar(direcao);
    }

    protected void Virar(float dir)
    {
        if (dir == 0f) return;
        sr.flipX = desenhoOlhaDireita ? dir < 0f : dir > 0f;
    }

    protected void Respirar(float intensidade = 0.05f)
    {
        float s = Mathf.Sin(Time.time * 8f + posInicial.x) * intensidade;
        transform.localScale = new Vector3(escalaBase.x * (1f - s), escalaBase.y * (1f + s), escalaBase.z);
    }

    protected float DistanciaKat => kat == null ? 999f : Mathf.Abs(kat.Pos.x - transform.position.x);
    protected float LadoKat => kat == null ? 1f : Mathf.Sign(kat.Pos.x - transform.position.x);

    protected Projetil Atirar(string sprite, Vector2 velocidade, float escala = 0.35f, float giro = 600f, float gravidade = 0f)
    {
        return Projetil.Criar(sprite, (Vector2)transform.position + Vector2.up * tamanho.y * 0.6f, velocidade, escala, giro, gravidade, transform.parent);
    }

    public static void ReiniciarTodos()
    {
        foreach (var i in Todos.ToArray()) i.Reiniciar();
        Projetil.LimparTodos();
    }

#if UNITY_EDITOR
    /// <summary>Mostra na Scene até onde o inimigo patrulha (esquerda/direita).</summary>
    void OnDrawGizmosSelected()
    {
        float y = transform.position.y + 0.1f;
        Gizmos.color = new Color(1f, 0.4f, 0.4f, 0.9f);
        Gizmos.DrawLine(new Vector3(esquerda, y, 0f), new Vector3(direita, y, 0f));
        Gizmos.DrawLine(new Vector3(esquerda, y - 0.3f, 0f), new Vector3(esquerda, y + 0.3f, 0f));
        Gizmos.DrawLine(new Vector3(direita, y - 0.3f, 0f), new Vector3(direita, y + 0.3f, 0f));
    }
#endif
}
