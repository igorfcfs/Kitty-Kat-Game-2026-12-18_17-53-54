using System.Collections.Generic;
using UnityEngine;

/// <summary>Shuriken, carimbo, folha de papel... Machuca a Kat ao encostar. Um soco/chute rebate.</summary>
public class Projetil : MonoBehaviour
{
    static readonly List<Projetil> todos = new List<Projetil>();

    public Vector2 vel;
    public float giro;
    public float gravidade;
    public float vida = 6f;
    public float raio = 0.3f;
    [Tooltip("Folha de papel: cai em ziguezague.")]
    public float ziguezague;
    /// <summary>Projétil da Kat (carimbo jogado no Barão): não machuca a Kat.</summary>
    public bool daKat;
    public System.Action<Projetil> aoAcertarAlvo;
    public Transform alvo;

    KatController kat;
    float t;
    float baseX;
    int golpeRebatido = -1;

    public static Projetil Criar(string sprite, Vector2 pos, Vector2 vel, float escala, float giro, float gravidade, Transform pai)
    {
        var go = new GameObject("Projetil " + sprite);
        if (pai != null) go.transform.SetParent(pai, true);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * escala;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Arte.S(sprite);
        sr.sortingOrder = 30;
        var p = go.AddComponent<Projetil>();
        p.vel = vel; p.giro = giro; p.gravidade = gravidade;
        p.raio = Mathf.Max(0.2f, escala * 0.9f);
        return p;
    }

    void OnEnable() { todos.Add(this); }
    void OnDisable() { todos.Remove(this); }

    void Start()
    {
        kat = FindAnyObjectByType<KatController>();
        baseX = transform.position.x;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        t += dt;
        vel.y += gravidade * dt;
        var p = transform.position + (Vector3)(vel * dt);
        if (ziguezague > 0f)
        {
            baseX += vel.x * dt;
            p.x = baseX + Mathf.Sin(t * 3f) * ziguezague;
        }
        if (alvo != null)
        {
            var d = (Vector2)(alvo.position + Vector3.up * 1.5f - transform.position);
            vel = Vector2.MoveTowards(vel, d.normalized * 12f, 40f * dt);
            if (d.magnitude < 1.2f)
            {
                aoAcertarAlvo?.Invoke(this);
                Destroy(gameObject);
                return;
            }
        }
        transform.position = p;
        transform.Rotate(0f, 0f, giro * dt);
        if (t > vida) { Destroy(gameObject); return; }

        if (kat == null || kat.Morta || daKat) return;

        var c = (Vector2)transform.position;
        if (kat.GolpeAtivo && kat.GolpeId != golpeRebatido && kat.AreaGolpe.Contains(c))
        {
            golpeRebatido = kat.GolpeId;
            Efeitos.Estrelinhas(c, 4);
            Som.Tocar("pa", 1.4f);
            Destroy(gameObject);
            return;
        }
        var a = kat.Area;
        a.xMin += 0.1f; a.xMax -= 0.1f; a.yMax -= 0.15f;
        float dx = Mathf.Max(a.xMin - c.x, 0f, c.x - a.xMax);
        float dy = Mathf.Max(a.yMin - c.y, 0f, c.y - a.yMax);
        if (dx * dx + dy * dy < raio * raio)
        {
            kat.ReceberDano(1, c.x);
            Destroy(gameObject);
        }
    }

    public static void LimparTodos()
    {
        foreach (var p in todos.ToArray()) if (p != null) Destroy(p.gameObject);
    }
}
