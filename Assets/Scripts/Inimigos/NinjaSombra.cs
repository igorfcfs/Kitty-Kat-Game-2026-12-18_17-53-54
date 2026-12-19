using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ninja Sombra (faixa roxa): no escuro só aparecem 2 olhos. Quando a Kat chega perto (lanterna),
/// aparece, mostra 3 shurikens "fantasmas", lança em leque e pula para o outro telhado.
/// Derrota: chute (voador) ou pisar. Vida 3 (roteiro 7.2).
/// </summary>
public class NinjaSombra : Inimigo
{
    [Tooltip("Para onde ele pula depois de atacar (alterna com a posição inicial).")]
    public Vector3 outroTelhado;
    bool agindo;
    bool aparecido;
    readonly List<GameObject> fantasmas = new List<GameObject>();

    protected override void Awake()
    {
        base.Awake();
        ehNinja = true;
        vidaMaxima = 3;
        Vida = 3;
        aceitaSoco = false;
        desenhoOlhaDireita = false;
    }

    protected override void Start()
    {
        base.Start();
        Esconder();
    }

    void Esconder()
    {
        aparecido = false;
        sr.sprite = Arte.S("ninja_olhos");
        causaDanoAoEncostar = false;
        pisavel = false;
        aceitaChute = false;
    }

    protected override void Comportamento()
    {
        if (agindo || kat == null) return;
        if (!aparecido && DistanciaKat < 5f) StartCoroutine(Ataque());
    }

    IEnumerator Ataque()
    {
        agindo = true;
        aparecido = true;
        sr.sprite = spriteBase;
        causaDanoAoEncostar = pisavel = aceitaChute = true;
        Efeitos.Fumaca(Area.center, 0.7f);
        Virar(LadoKat);

        // aviso: 3 shurikens fantasmas
        float lado = LadoKat;
        var dirs = new[] { new Vector2(lado, 0.35f), new Vector2(lado, 0f), new Vector2(lado, -0.35f) };
        foreach (var d in dirs)
        {
            var g = new GameObject("fantasma");
            g.transform.SetParent(transform.parent, true);
            g.transform.position = transform.position + Vector3.up * 0.8f + (Vector3)(d.normalized * 1.1f);
            g.transform.localScale = Vector3.one * 0.3f;
            var s = g.AddComponent<SpriteRenderer>();
            s.sprite = Arte.S("shuriken");
            s.color = new Color(1f, 1f, 1f, 0.35f);
            s.sortingOrder = 29;
            fantasmas.Add(g);
        }
        yield return new WaitForSeconds(0.8f);
        LimparFantasmas();
        foreach (var d in dirs) Atirar("shuriken", d.normalized * 4.2f);
        Som.Tocar("whoosh", 1.4f);
        yield return new WaitForSeconds(1.2f);

        // pula para o outro telhado
        var de = transform.position;
        var para = Vector3.Distance(de, posInicial) < 0.5f && outroTelhado != Vector3.zero ? outroTelhado : posInicial;
        float t = 0f;
        while (t < 0.7f)
        {
            t += Time.deltaTime;
            float k = t / 0.7f;
            transform.position = Vector3.Lerp(de, para, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 2.5f;
            yield return null;
        }
        Esconder();
        yield return new WaitForSeconds(1.5f);
        agindo = false;
    }

    void LimparFantasmas()
    {
        foreach (var g in fantasmas) if (g != null) Destroy(g);
        fantasmas.Clear();
    }

    protected override void Derrotar()
    {
        LimparFantasmas();
        base.Derrotar();
    }

    public override void Reiniciar()
    {
        LimparFantasmas();
        base.Reiniciar();
        agindo = false;
        Esconder();
    }
}
