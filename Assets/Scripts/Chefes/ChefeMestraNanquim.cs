using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mestra Nanquim (fim da fase 4, roteiro 7.3).
/// Etapa 1 (3 acertos): Corte em linha (corre de um lado até o MEIO do telhado: pule por cima) e Chuva de
/// shuriken (5 shurikens caindo onde há sombras no chão). Depois de cada corrida ela para no meio da arena,
/// ofegante, por alguns segundos: é a hora de pisar, socar ou chutar.
/// Etapa 2 (3 acertos): cria 2 clones. Só a verdadeira tem a faixa. Clones somem com 1 golpe.
/// </summary>
public class ChefeMestraNanquim : Chefe
{
    public float xMin, xMax, chaoY;
    public Vector3[] chamines;
    [Tooltip("Distância das bordas da arena até onde ela anda (fica do lado de dentro das chaminés).")]
    public float bordaInterna = 5.5f;
    [Tooltip("Quantos segundos ela fica cansada no meio da arena (janela para acertar).")]
    public float tempoCansada = 2.6f;

    float Esq => xMin + bordaInterna;
    float Dir => xMax - bordaInterna;
    float Meio => (xMin + xMax) * 0.5f;

    int etapa;
    bool vulneravel;
    /// <summary>Só machuca a Kat enquanto está correndo/investindo. Parada, encostar não dá dano.</summary>
    bool perigosa;
    Coroutine luta;
    readonly List<Transform> clones = new List<Transform>();
    readonly List<GameObject> lixo = new List<GameObject>();

    void Awake()
    {
        nome = "Mestra Nanquim";
        VidaMaxima = 6;
        Vida = 6;
        tamanho = new Vector2(1.1f, 2.0f);
        CriarVisual("mestra", 2.3f);
    }

    public override void Comecar()
    {
        Lutando = true;
        etapa = Vida > 3 ? 1 : 2;
        luta = StartCoroutine(etapa == 1 ? Etapa1() : Etapa2());
    }

    void Update()
    {
        if (!Lutando || Kat == null) return;
        if (vulneravel)
        {
            if (KatAcertou(Area, true, true)) AcertouVerdadeira();
        }
        else if (!PisouSemEfeito(Area) && perigosa) DanoSeNaoEstiverEmCima(Area);

        if (etapa == 2)
        {
            for (int i = clones.Count - 1; i >= 0; i--)
            {
                var c = clones[i];
                if (c == null || !c.gameObject.activeSelf) continue;
                var r = new Rect(c.position.x - tamanho.x * 0.5f, c.position.y, tamanho.x, tamanho.y);
                if (KatAcertou(r, true, true))
                {
                    Efeitos.Fumaca(r.center, 0.8f);
                    c.gameObject.SetActive(false);
                }
                else if (perigosa) DanoSeNaoEstiverEmCima(r);
            }
        }
    }

    /// <summary>A Kat caiu em cima dela fora da janela de acerto: só quica, sem dano para ninguém.</summary>
    bool PisouSemEfeito(Rect area)
    {
        var k = Kat;
        if (k == null || k.Morta || k.Vel.y >= 0f || !k.Area.Overlaps(area) || k.Pos.y < area.yMin + area.height * 0.45f) return false;
        k.Quicar();
        Som.Tocar("boing", 0.8f);
        return true;
    }

    /// <summary>Dano por encostar, mas não se a Kat estiver passando por cima (pulo sobre a corrida).</summary>
    void DanoSeNaoEstiverEmCima(Rect area)
    {
        var k = Kat;
        if (k == null || k.Morta || !k.Area.Overlaps(area)) return;
        if (k.Pos.y > area.yMin + area.height * 0.55f) return;
        k.ReceberDano(1, area.center.x);
    }

    void AcertouVerdadeira()
    {
        Machucar();
        Efeitos.Texto(Kat.Pos + Vector2.up * 2.4f, "Achei você!", Arte.Rosa, 44f, 1f);
        vulneravel = false;
        if (Vida <= 0) { StartCoroutine(Derrota()); return; }
        if (luta != null) StopCoroutine(luta);
        perigosa = false;
        if (sr != null) sr.color = Color.white;
        if (visual != null) visual.localScale = new Vector3(EscalaX, EscalaY, 1f);
        if (Vida == 3) { etapa = 2; luta = StartCoroutine(Etapa2()); }
        else luta = StartCoroutine(etapa == 1 ? Etapa1() : Etapa2());
    }

    float LadoMaisLonge => Kat != null && Kat.Pos.x < Meio ? Dir : Esq;

    IEnumerator Etapa1()
    {
        // pula para o lado mais longe da Kat
        yield return Saltar(transform.position, new Vector3(LadoMaisLonge, chaoY, 0f), 0.6f, 2.5f);
        int ciclo = 0;
        while (true)
        {
            if (ciclo % 2 == 1 && chamines != null && chamines.Length > 0) yield return ChuvaDeShuriken();
            yield return CorteEmLinha();
            // ofegante no meio do telhado: janela de acerto
            vulneravel = true;
            Efeitos.Texto(transform.position + Vector3.up * 2.6f, "Ufa... (agora!)", Arte.Amarelo, 40f, 1.6f);
            float t = 0f;
            while (t < tempoCansada)
            {
                t += Time.deltaTime;
                visual.localScale = new Vector3(EscalaX * 1.05f, EscalaY * (0.9f + Mathf.Sin(Time.time * 14f) * 0.04f), 1f);
                sr.color = Mathf.Repeat(Time.time * 3f, 1f) < 0.5f ? new Color(1f, 0.85f, 0.9f) : Color.white;
                yield return null;
            }
            sr.color = Color.white;
            visual.localScale = new Vector3(EscalaX, EscalaY, 1f);
            vulneravel = false;
            // recupera o fôlego pulando para o lado longe da Kat
            yield return Saltar(transform.position, new Vector3(LadoMaisLonge, chaoY, 0f), 0.6f, 2.5f);
            ciclo++;
        }
    }

    float escX, escY;
    float EscalaX { get { if (escX == 0f) { escX = visual.localScale.x; escY = visual.localScale.y; } return escX; } }
    float EscalaY { get { if (escX == 0f) { escX = visual.localScale.x; escY = visual.localScale.y; } return escY; } }

    IEnumerator CorteEmLinha()
    {
        // corre até o meio do telhado e para ali (sempre num lugar que a Kat alcança)
        float destino = Meio;
        float dir = Mathf.Abs(destino - transform.position.x) > 0.1f ? Mathf.Sign(destino - transform.position.x) : 1f;
        Virar(dir, false);
        // aviso 0,6 s: agacha e pisca
        Som.Tocar("tsc");
        float t = 0f;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            visual.localScale = new Vector3(EscalaX * 1.1f, EscalaY * 0.88f, 1f);
            sr.color = Mathf.Repeat(Time.time * 10f, 1f) < 0.5f ? new Color(1f, 0.95f, 0.5f) : Color.white;
            yield return null;
        }
        sr.color = Color.white;
        visual.localScale = new Vector3(EscalaX, EscalaY, 1f);
        Som.Tocar("whoosh", 0.9f);
        perigosa = true;
        while (Mathf.Abs(transform.position.x - destino) > 0.05f)
        {
            var p = transform.position;
            p.x = Mathf.MoveTowards(p.x, destino, 10f * Time.deltaTime);
            transform.position = p;
            yield return null;
        }
        perigosa = false;
    }

    IEnumerator ChuvaDeShuriken()
    {
        var ch = chamines[Random.Range(0, chamines.Length)];
        yield return Saltar(transform.position, ch, 0.7f, 3f);
        var marcas = new List<SpriteRenderer>();
        var xs = new List<float>();
        for (int i = 0; i < 5; i++)
        {
            float x = Mathf.Lerp(xMin + 1f, xMax - 1f, (i + Random.Range(0.1f, 0.9f)) / 5f);
            xs.Add(x);
            marcas.Add(Aviso(new Rect(x - 0.5f, chaoY + 0.02f, 1f, 0.18f), new Color(0.1f, 0.05f, 0.2f, 0.55f)));
        }
        Som.Tocar("tsc", 1.3f);
        yield return new WaitForSeconds(0.9f);
        foreach (var m in marcas) if (m != null) Destroy(m.gameObject);
        foreach (var x in xs)
            Projetil.Criar("shuriken", new Vector2(x, chaoY + 9f), new Vector2(0f, -7f), 0.35f, 700f, 0f, transform.parent).vida = 2f;
        yield return new WaitForSeconds(1.4f);
        yield return Saltar(transform.position, new Vector3(LadoMaisLonge, chaoY, 0f), 0.7f, 2f);
    }

    IEnumerator Etapa2()
    {
        if (clones.Count == 0)
        {
            Efeitos.Texto(transform.position + Vector3.up * 2.8f, "Você me vê... e agora não vê!", Color.white, 40f, 2f);
            yield return new WaitForSeconds(1f);
        }
        while (true)
        {
            // embaralha posições e cria/reativa os clones
            Efeitos.Fumaca(Area.center);
            var xs = new List<float> { Esq, Meio, Dir };
            for (int i = 0; i < xs.Count; i++) { int j = Random.Range(i, xs.Count); var tmp = xs[i]; xs[i] = xs[j]; xs[j] = tmp; }
            transform.position = new Vector3(xs[0], chaoY, 0f);
            for (int i = 0; i < 2; i++)
            {
                if (clones.Count <= i) clones.Add(CriarClone());
                clones[i].position = new Vector3(xs[i + 1], chaoY, 0f);
                clones[i].gameObject.SetActive(true);
                Efeitos.Fumaca(clones[i].position + Vector3.up, 0.7f);
            }
            vulneravel = true;
            // pequenas investidas na direção da Kat
            for (int rodada = 0; rodada < 3; rodada++)
            {
                yield return new WaitForSeconds(1.6f);
                float alvo = Kat.Pos.x;
                float t = 0f;
                var ini = transform.position;
                var iniC = new Vector3[clones.Count];
                for (int i = 0; i < clones.Count; i++) iniC[i] = clones[i].position;
                Som.Tocar("whoosh", 1.1f);
                perigosa = true;
                while (t < 0.4f)
                {
                    t += Time.deltaTime;
                    float k = t / 0.4f;
                    transform.position = new Vector3(Mathf.Clamp(Mathf.Lerp(ini.x, ini.x + Mathf.Sign(alvo - ini.x) * 2f, k), Esq - 1f, Dir + 1f), chaoY, 0f);
                    for (int i = 0; i < clones.Count; i++)
                    {
                        float cx = iniC[i].x;
                        clones[i].position = new Vector3(Mathf.Clamp(Mathf.Lerp(cx, cx + Mathf.Sign(alvo - cx) * 2f, k), Esq - 1f, Dir + 1f), chaoY, 0f);
                    }
                    Virar(Mathf.Sign(alvo - transform.position.x), false);
                    yield return null;
                }
                perigosa = false;
            }
        }
    }

    Transform CriarClone()
    {
        var go = new GameObject("Clone da Mestra");
        go.transform.SetParent(transform.parent, false);
        var s = go.AddComponent<SpriteRenderer>();
        s.sprite = Arte.S("mestra_clone");
        s.sortingOrder = 11;
        float h = s.sprite.bounds.size.y;
        var vis = go.transform;
        vis.localScale = Vector3.one * (2.3f / h);
        // pivot na base: o sprite provisório tem pivô embaixo
        lixo.Add(go);
        return go.transform;
    }

    IEnumerator Derrota()
    {
        Lutando = false;
        vulneravel = false;
        perigosa = false;
        if (luta != null) StopCoroutine(luta);
        foreach (var c in clones) if (c != null) { Efeitos.Fumaca(c.position + Vector3.up, 0.8f); c.gameObject.SetActive(false); }
        Projetil.LimparTodos();
        visual.localScale = new Vector3(EscalaX * 1.1f, EscalaY * 0.75f, 1f); // ajoelhada
        Efeitos.Texto(transform.position + Vector3.up * 2.4f, "Hah... hah...", Color.white, 36f, 1.5f);
        yield return new WaitForSeconds(1.2f);
        if (aoVencer != null) aoVencer.Executar();
    }

    public override void Reiniciar()
    {
        StopAllCoroutines();
        Projetil.LimparTodos();
        vulneravel = false;
        perigosa = false;
        foreach (var c in clones) if (c != null) c.gameObject.SetActive(false);
        if (visual != null) visual.localScale = new Vector3(EscalaX, EscalaY, 1f);
        if (sr != null) sr.color = Color.white;
        // volta ao começo da etapa atual
        Vida = Vida > 3 ? 6 : 3;
        transform.position = new Vector3(Dir, chaoY, 0f);
        if (Lutando) Comecar();
    }
}
