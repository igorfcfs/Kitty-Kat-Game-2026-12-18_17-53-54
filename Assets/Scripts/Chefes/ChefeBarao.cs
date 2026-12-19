using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Barão Gravatão, chefe final (roteiro 7.3).
/// Etapa 1 "Reunião": gravata-chicote (sombra vermelha avisa) e cadeira giratória (pule por cima).
///   Depois da cadeira fica tonto em cima da mesa: pise na cabeça.
/// Etapa 2 "Hora extra": chuva de papelada e grampeador gigante (a metade da arena brilha vermelho 1 s antes).
///   A gravata fica presa no grampeador por 2 s: soco/chute na gravata.
/// Etapa 3 "Departamento de Carimbos": tudo junto + 2 Pombos-Carimbo. Pisados, largam um carimbo:
///   aperte soco perto dele para jogar no Barão. Carimbo acertado deixa o Barão tonto: pise.
/// </summary>
public class ChefeBarao : Chefe
{
    public static new ChefeBarao Atual;

    public float xMin, xMax, chaoY;
    public Vector3 topoDaMesa;
    [Header("Etapa 3: prefabs que o Barão chama")]
    public PomboCarimbo prefabPombo;
    public Coletavel prefabCarimbo;

    int etapa;
    bool tonto;
    /// <summary>Só machuca por encostar enquanto gira na cadeira. Parado, encostar não dá dano.</summary>
    bool perigoso;
    Rect alvoGravata;
    bool gravataPresa;
    Coroutine luta;
    float escX, escY;
    readonly List<PomboCarimbo> pombos = new List<PomboCarimbo>();
    readonly List<GameObject> temporarios = new List<GameObject>();

    void Awake()
    {
        nome = "Barão Gravatão";
        VidaMaxima = 9;
        Vida = 9;
        tamanho = new Vector2(1.9f, 2.9f);
        CriarVisual("barao", 3.3f, 12);
        escX = visual.localScale.x;
        escY = visual.localScale.y;
    }

    protected override void OnEnable() { base.OnEnable(); Atual = this; }
    protected override void OnDisable() { base.OnDisable(); if (Atual == this) Atual = null; }

    public override void Comecar()
    {
        Lutando = true;
        etapa = Vida > 6 ? 1 : Vida > 3 ? 2 : 3;
        luta = StartCoroutine(Ciclo());
    }

    float Centro => (xMin + xMax) * 0.5f;

    void Update()
    {
        if (!Lutando || Kat == null) return;
        var area = AreaAtual();
        if (tonto)
        {
            if (KatAcertou(area, true, true)) Acertou();
        }
        else if (!PisouSemEfeito(area) && perigoso)
        {
            // o corpo que machuca é mais estreito que o desenho, e quem passa por cima não toma dano
            var corpo = new Rect(area.center.x - 0.65f, area.y, 1.3f, area.height);
            var k = Kat;
            if (k.Area.Overlaps(corpo) && k.Pos.y < corpo.yMin + corpo.height * 0.55f) k.ReceberDano(1, corpo.center.x);
        }
        // gravata presa no grampeador: vale acertar a gravata OU o próprio Barão (ele está preso)
        if (gravataPresa && !tonto && (KatAcertou(alvoGravata, true, true) || KatAcertou(area, true, true))) Acertou();
    }

    /// <summary>Caiu na cabeça dele fora da hora: a Kat só quica, sem dano.</summary>
    bool PisouSemEfeito(Rect area)
    {
        var k = Kat;
        if (k == null || k.Morta || k.Vel.y >= 0f || !k.Area.Overlaps(area) || k.Pos.y < area.yMin + area.height * 0.45f) return false;
        k.Quicar();
        Som.Tocar("boing", 0.7f);
        return true;
    }

    Rect AreaAtual()
    {
        float h = tamanho.y * (visual.localScale.y / escY);
        return new Rect(transform.position.x - tamanho.x * 0.5f, transform.position.y, tamanho.x, h);
    }

    void Acertou()
    {
        Machucar();
        tonto = false;
        gravataPresa = false;
        perigoso = false;
        if (luta != null) StopCoroutine(luta);
        LimparTemporarios();
        visual.localRotation = Quaternion.identity;
        visual.localScale = new Vector3(escX, escY, 1f);
        if (Vida <= 0) { StartCoroutine(Derrota()); return; }
        int nova = Vida > 6 ? 1 : Vida > 3 ? 2 : 3;
        if (nova != etapa)
        {
            etapa = nova;
            Projetil.LimparTodos();
            string fala = etapa == 2 ? "Isso é... altamente irregular!" : "Departamento de Carimbos, AGORA!";
            Efeitos.Texto(transform.position + Vector3.up * 3.8f, fala, Color.white, 46f, 2.2f);
            Som.Tocar("ei", 0.6f);
        }
        luta = StartCoroutine(Ciclo(1.2f));
    }

    IEnumerator Ciclo(float espera = 0.5f)
    {
        yield return new WaitForSeconds(espera);
        if (transform.position.y > chaoY + 0.1f)
            yield return Saltar(transform.position, new Vector3(Kat.Pos.x < Centro ? xMax - 2f : xMin + 2f, chaoY, 0f), 0.7f, 2f);
        if (etapa == 3) GarantirPombos();
        while (true)
        {
            if (etapa == 1)
            {
                yield return GravataChicote();
                yield return GravataChicote();
                yield return CadeiraGiratoria();
                yield return TontoNaMesa(3.5f);
            }
            else if (etapa == 2)
            {
                yield return ChuvaDePapelada(3f);
                yield return Grampeador();
                yield return Tonto(2.5f); // cansou de puxar a gravata: outra chance de acertar
            }
            else
            {
                yield return GravataChicote();
                yield return ChuvaDePapelada(2.5f);
                GarantirPombos();
                yield return CadeiraGiratoria();
                yield return Tonto(3f); // além do carimbo, a cadeira também deixa ele tonto
            }
        }
    }

    IEnumerator GravataChicote()
    {
        Virar(Mathf.Sign(Kat.Pos.x - transform.position.x), false);
        float x = Kat.Pos.x;
        var zona = new Rect(x - 1.1f, chaoY, 2.2f, 7f);
        var aviso = Aviso(new Rect(zona.x, chaoY + 0.02f, zona.width, 0.25f), new Color(0.9f, 0.2f, 0.25f, 0.6f));
        temporarios.Add(aviso.gameObject);
        Som.Tocar("tsc", 0.8f);
        float t = 0f;
        while (t < 0.8f) { t += Time.deltaTime; aviso.color = new Color(0.9f, 0.2f, 0.25f, 0.3f + Mathf.PingPong(t * 3f, 0.5f)); yield return null; }
        Destroy(aviso.gameObject);
        // a gravata bate em linha
        var g = Aviso(new Rect(x - 0.45f, chaoY, 0.9f, 6.5f), Arte.Vermelho);
        g.sortingOrder = 15;
        temporarios.Add(g.gameObject);
        Som.Tocar("carimbo", 0.7f);
        CameraKat.Tremer(0.12f, 0.15f);
        t = 0f;
        while (t < 0.3f) { t += Time.deltaTime; DanoContato(zona); yield return null; }
        Destroy(g.gameObject);
        yield return new WaitForSeconds(0.4f);
    }

    IEnumerator CadeiraGiratoria()
    {
        float destino = transform.position.x < Centro ? xMax - 1.5f : xMin + 1.5f;
        Efeitos.Texto(transform.position + Vector3.up * 3.6f, "Reunião!", Color.white, 40f, 0.8f);
        Som.Tocar("whoosh", 0.7f);
        float t = 0f;
        // gira encolhido (dá para pular por cima)
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            visual.localScale = new Vector3(escX, Mathf.Lerp(escY, escY * 0.5f, t / 0.5f), 1f);
            visual.Rotate(0f, 0f, 720f * Time.deltaTime);
            yield return null;
        }
        perigoso = true;
        while (Mathf.Abs(transform.position.x - destino) > 0.05f)
        {
            var p = transform.position;
            p.x = Mathf.MoveTowards(p.x, destino, 8f * Time.deltaTime);
            transform.position = p;
            visual.Rotate(0f, 0f, 900f * Time.deltaTime);
            yield return null;
        }
        perigoso = false;
        visual.localRotation = Quaternion.identity;
        visual.localScale = new Vector3(escX, escY, 1f);
    }

    /// <summary>Depois da cadeira ele fica tonto no chão, onde parou (fácil de alcançar com pisão, soco ou chute).</summary>
    IEnumerator TontoNaMesa(float duracao)
    {
        yield return Tonto(duracao);
        yield return Saltar(transform.position, new Vector3(Kat.Pos.x < Centro ? xMax - 2f : xMin + 2f, chaoY, 0f), 0.7f, 2f);
    }

    IEnumerator Tonto(float duracao)
    {
        tonto = true;
        Efeitos.Texto(transform.position + Vector3.up * 3.6f, "Ui... tonto...", Arte.Amarelo, 40f, 1.2f);
        float t = 0f;
        while (t < duracao && tonto)
        {
            t += Time.deltaTime;
            visual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 8f) * 8f);
            if (Mathf.Repeat(t, 0.5f) < Time.deltaTime) Efeitos.Estrelinhas(transform.position + Vector3.up * 3.3f, 2, 1.5f);
            yield return null;
        }
        tonto = false;
        visual.localRotation = Quaternion.identity;
    }

    IEnumerator ChuvaDePapelada(float duracao)
    {
        Efeitos.Texto(transform.position + Vector3.up * 3.6f, "Papelada!", Color.white, 40f, 0.8f);
        float t = 0f;
        while (t < duracao)
        {
            t += 0.3f;
            var cam = Camera.main.transform.position;
            var p = Projetil.Criar("folha", new Vector2(Random.Range(xMin + 0.5f, xMax - 0.5f), cam.y + 6.5f),
                new Vector2(0f, -2.4f), 0.45f, 90f, 0f, transform.parent);
            p.ziguezague = 0.8f;
            p.vida = 6f;
            yield return new WaitForSeconds(0.3f);
        }
    }

    IEnumerator Grampeador()
    {
        bool esquerda = Kat.Pos.x < Centro;
        var metade = esquerda ? Rect.MinMaxRect(xMin, chaoY, Centro, chaoY + 1.4f) : Rect.MinMaxRect(Centro, chaoY, xMax, chaoY + 1.4f);
        var aviso = Aviso(new Rect(metade.x, chaoY + 0.02f, metade.width, 0.35f), new Color(1f, 0.2f, 0.25f, 0.5f));
        temporarios.Add(aviso.gameObject);
        Som.Tocar("ei", 0.8f);
        float t = 0f;
        while (t < 1f) { t += Time.deltaTime; aviso.color = new Color(1f, 0.2f, 0.25f, 0.25f + Mathf.PingPong(t * 4f, 0.5f)); yield return null; }
        Destroy(aviso.gameObject);

        // grampeador cai
        var go = new GameObject("Grampeador");
        go.transform.SetParent(transform.parent, false);
        temporarios.Add(go);
        var s = go.AddComponent<SpriteRenderer>();
        s.sprite = Arte.S("grampeador");
        s.sortingOrder = 14;
        float esc = metade.width / s.sprite.bounds.size.x;
        go.transform.localScale = new Vector3(esc, esc, 1f);
        var alto = new Vector3(metade.center.x, chaoY + 7f, 0f);
        var baixo = new Vector3(metade.center.x, chaoY + 0.6f, 0f);
        t = 0f;
        while (t < 0.18f) { t += Time.deltaTime; go.transform.position = Vector3.Lerp(alto, baixo, t / 0.18f); yield return null; }
        Som.Tocar("carimbo", 0.5f);
        CameraKat.Tremer(0.2f, 0.25f);
        t = 0f;
        while (t < 0.2f) { t += Time.deltaTime; DanoContato(metade); yield return null; }

        // gravata presa: 2 s para bater nela
        float gx = esquerda ? metade.xMax - 1f : metade.xMin + 1f;
        alvoGravata = new Rect(gx - 0.5f, chaoY, 1f, 2.2f);
        var gr = Aviso(alvoGravata, Arte.Vermelho);
        gr.sortingOrder = 16;
        temporarios.Add(gr.gameObject);
        Efeitos.Texto(new Vector3(gx, chaoY + 3f, 0f), "Gravata presa! Bata nele!", Arte.Amarelo, 40f, 1.5f);
        gravataPresa = true;
        t = 0f;
        while (t < 3f && gravataPresa) { t += Time.deltaTime; gr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 20f) * 4f); yield return null; }
        gravataPresa = false;
        LimparTemporarios();
        yield return new WaitForSeconds(0.6f);
    }

    // ---- etapa 3: pombos e carimbos

    void GarantirPombos()
    {
        pombos.RemoveAll(p => p == null || p.Derrotado);
        while (pombos.Count < 2)
        {
            if (prefabPombo == null) return;
            float x = pombos.Count == 0 ? xMin + 3f : xMax - 3f;
            var p = Instantiate(prefabPombo, new Vector3(x, chaoY + 5.2f, 0f), Quaternion.identity, transform.parent);
            p.esquerda = xMin + 1f;
            p.direita = xMax - 1f;
            p.largaCarimboItem = true;
            p.intervalo = 3.5f;
            p.aoLargarCarimbo = pos =>
            {
                if (prefabCarimbo == null) return;
                var item = Instantiate(prefabCarimbo, new Vector3(Mathf.Clamp(pos.x, xMin + 1f, xMax - 1f), chaoY + 0.4f, 0f), Quaternion.identity, transform.parent);
                item.flutua = false;
                Efeitos.Texto(item.transform.position + Vector3.up * 1.2f, "Soco para jogar!", Arte.Amarelo, 36f, 2f);
            };
            pombos.Add(p);
        }
    }

    /// <summary>A Kat apertou soco perto de um carimbo.</summary>
    public void CarimboJogado(Vector3 de)
    {
        var p = Projetil.Criar("carimbo", (Vector2)de + Vector2.up * 0.8f, Vector2.up * 6f, 0.4f, 720f, 0f, transform.parent);
        p.daKat = true;
        p.alvo = transform;
        p.vida = 4f;
        p.aoAcertarAlvo = _ =>
        {
            Som.Tocar("carimbo");
            Efeitos.Texto(transform.position + Vector3.up * 3.6f, "NEGADO?!", Arte.Vermelho, 48f, 1f);
            if (luta != null) StopCoroutine(luta);
            LimparTemporarios();
            visual.localRotation = Quaternion.identity;
            visual.localScale = new Vector3(escX, escY, 1f);
            luta = StartCoroutine(TontoDoCarimbo());
        };
        Som.Tocar("whoosh");
    }

    IEnumerator TontoDoCarimbo()
    {
        if (transform.position.y > chaoY + 0.1f)
            yield return Saltar(transform.position, new Vector3(transform.position.x, chaoY, 0f), 0.4f, 0.5f);
        yield return Tonto(3f);
        luta = StartCoroutine(Ciclo(0.2f));
    }

    void LimparTemporarios()
    {
        foreach (var g in temporarios) if (g != null) Destroy(g);
        temporarios.Clear();
    }

    IEnumerator Derrota()
    {
        Lutando = false;
        perigoso = false;
        tonto = false;
        LimparTemporarios();
        Projetil.LimparTodos();
        foreach (var p in pombos) if (p != null) Destroy(p.gameObject);
        pombos.Clear();
        yield return Saltar(transform.position, new Vector3(Centro + 2.5f, chaoY, 0f), 0.6f, 1.5f);
        Virar(-1f, false);
        yield return new WaitForSeconds(0.6f);
        if (aoVencer != null) aoVencer.Executar();
    }

    /// <summary>Para o Roteiro (Chamar Evento): começa a transformação em Tito.</summary>
    public void ComecarVirarTito() => StartCoroutine(VirarTito());

    /// <summary>Final: a gravata cai e ele vira o Tito (encolhe um pouco e ronrona).</summary>
    public IEnumerator VirarTito()
    {
        Efeitos.Coracoes(transform.position + Vector3.up * 2f, 14, 3f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            float k = t;
            visual.localScale = new Vector3(escX * Mathf.Lerp(1f, 0.85f, k), escY * Mathf.Lerp(1f, 0.85f, k), 1f);
            sr.color = Color.Lerp(Color.white, new Color(1f, 0.92f, 0.95f), k);
            yield return null;
        }
    }

    public override void Reiniciar()
    {
        StopAllCoroutines();
        LimparTemporarios();
        Projetil.LimparTodos();
        tonto = false;
        gravataPresa = false;
        perigoso = false;
        visual.localRotation = Quaternion.identity;
        visual.localScale = new Vector3(escX, escY, 1f);
        if (sr != null) sr.color = Color.white;
        Vida = Vida > 6 ? 9 : Vida > 3 ? 6 : 3;
        transform.position = new Vector3(xMax - 2f, chaoY, 0f);
        if (Lutando) Comecar();
    }
}
