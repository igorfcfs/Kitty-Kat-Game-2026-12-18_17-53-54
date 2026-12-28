using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Barão Gravatão, chefe final (roteiro 7.3).
/// O desenho fica no filho "Visual" (SpriteRenderer + Animator, Assets/Animations/Barao/Barao.controller):
/// cada ação daqui toca o estado de mesmo nome. Ele foi desenhado olhando para a esquerda.
/// Etapa 1 "Reunião": anda até a Kat, gravata-chicote (faixa vermelha avisa o alcance), soco se ela estiver colada
///   e cadeira giratória (pule por cima).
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
    [Header("Movimento e golpes (unidades do mundo)")]
    public float velocidadeAndando = 2f;
    [Tooltip("Até onde a gravata-chicote chega, contando do meio do Barão.")]
    public float alcanceChicote = 3.2f;
    [Tooltip("Altura do golpe da gravata: a Kat escapa pulando por cima.")]
    public float alturaChicote = 1.7f;
    [Tooltip("Com a Kat mais perto do que isto, ele troca o chicote por um soco.")]
    public float distanciaSoco = 1.7f;
    public float alcanceSoco = 2f;
    [Header("Etapa 3: prefabs que o Barão chama")]
    public PomboCarimbo prefabPombo;
    public Coletavel prefabCarimbo;

    static readonly int Parado = Animator.StringToHash("Parado"), Caminhar = Animator.StringToHash("Caminhar"),
        SocoAnim = Animator.StringToHash("Soco"), Chicote = Animator.StringToHash("Chicote"),
        GravataPresa = Animator.StringToHash("GravataPresa"), Chamar = Animator.StringToHash("Chamar"),
        Pular = Animator.StringToHash("Pular"), DanoAnim = Animator.StringToHash("Dano"),
        TontoAnim = Animator.StringToHash("Tonto"), Bravo = Animator.StringToHash("Bravo"),
        Falar = Animator.StringToHash("Falar"), Espirro = Animator.StringToHash("Espirro"),
        Ronronar = Animator.StringToHash("Ronronar"), CadeiraVira = Animator.StringToHash("CadeiraVira"),
        CadeiraGira = Animator.StringToHash("CadeiraGira");

    Animator anim;
    int estado;
    Fala falaVista;
    bool sentado, espirrou, ronronando;
    /// <summary>1 = em pé; na cadeira a área de acerto fica mais baixa.</summary>
    float fatorAltura = 1f;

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
        anim = visual.GetComponent<Animator>();
        // a fase começa com ele de costas na cadeira ("Você está atrasada para a reunião.")
        sentado = true;
        Tocar(CadeiraVira, 0f);
    }

    /// <summary>Toca um estado do Animator do começo (ou de um ponto entre 0 e 1). Sem Animator, não faz nada.</summary>
    void Tocar(int novo, float velocidade = 1f, float inicio = 0f)
    {
        estado = novo;
        if (anim == null || anim.runtimeAnimatorController == null) return;
        anim.speed = velocidade;
        anim.Play(novo, 0, inicio);
    }

    /// <summary>Toca só se ainda não for o estado atual (para animações que repetem).</summary>
    void Manter(int novo, float velocidade = 1f)
    {
        if (estado != novo) Tocar(novo, velocidade);
        else if (anim != null) anim.speed = velocidade;
    }

    protected override void OnEnable() { base.OnEnable(); Atual = this; }
    protected override void OnDisable() { base.OnDisable(); if (Atual == this) Atual = null; }

    public override void Comecar()
    {
        sentado = false;
        Tocar(Parado);
        Lutando = true;
        etapa = Vida > 6 ? 1 : Vida > 3 ? 2 : 3;
        luta = StartCoroutine(Ciclo());
    }

    float Centro => (xMin + xMax) * 0.5f;

    /// <summary>Fora da luta, acompanha a conversa: fala, fica bravo, vira a cadeira, espirra.</summary>
    void AtuarNaConversa()
    {
        if (ronronando) return;
        var f = Dialogo.FalaAtual;
        if (f != falaVista)
        {
            falaVista = f;
            bool dele = f != null && f.quem == nome;
            if (dele && f.expressao == "de costas") return;
            if (sentado && f != null)
            {
                sentado = false;
                Som.Tocar("whoosh", 0.6f);
                Tocar(CadeiraVira);
                return;
            }
            if (dele && f.texto.StartsWith("Atchim"))
            {
                espirrou = true;
                Tocar(Espirro);
                return;
            }
            if (espirrou || (f == null && estado == Parado)) return;
            if (dele && estado == CadeiraVira) Som.Tocar("boing", 0.6f); // levanta da cadeira (fumaça não: ela congela com o jogo pausado)
            if (dele) Tocar(f.expressao == "bravo" ? Bravo : Falar);
        }
        // terminou a frase: fecha a boca (a cadeira e o espirro ficam no último quadro)
        if ((estado == Falar || estado == Bravo) && (f == null || f.quem != nome || Dialogo.FalaCompleta)) Tocar(Parado);
    }

    void Update()
    {
        // a conversa pausa o jogo (timeScale 0): enquanto ela está aberta, o desenho anda em tempo real
        var modo = Dialogo.Aberto ? AnimatorUpdateMode.UnscaledTime : AnimatorUpdateMode.Normal;
        if (anim != null && anim.updateMode != modo) anim.updateMode = modo;
        if (!Lutando) AtuarNaConversa();
        if (!Lutando || Kat == null) return;
        var area = AreaAtual();
        if (tonto)
        {
            if (KatAcertou(area, true, true)) Acertou();
        }
        else if (gravataPresa)
        {
            // gravata presa no grampeador: vale acertar a gravata OU o próprio Barão (ele está preso)
            if (KatAcertou(alvoGravata, true, true) || KatAcertou(area, true, true)) Acertou();
        }
        else if (!PisouSemEfeito(area) && perigoso)
        {
            // o corpo que machuca é mais estreito que o desenho, e quem passa por cima não toma dano
            var corpo = new Rect(area.center.x - 0.65f, area.y, 1.3f, area.height);
            var k = Kat;
            if (k.Area.Overlaps(corpo) && k.Pos.y < corpo.yMin + corpo.height * 0.55f) k.ReceberDano(1, corpo.center.x);
        }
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
        float h = tamanho.y * fatorAltura * (visual.localScale.y / escY);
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
        EmPe();
        Tocar(DanoAnim);
        if (Vida <= 0) { luta = StartCoroutine(Derrota()); return; }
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

    void EmPe()
    {
        fatorAltura = 1f;
        visual.localRotation = Quaternion.identity;
        visual.localScale = new Vector3(escX, escY, 1f);
    }

    /// <summary>Salto com a animação esticada para caber na duração.</summary>
    IEnumerator SaltarPara(Vector3 para, float duracao, float altura)
    {
        Virar(para.x - transform.position.x, false);
        Tocar(Pular, 0.8f * 0.667f / duracao, 0.2f);
        yield return Saltar(transform.position, para, duracao, altura);
        Som.Tocar("boing", 0.5f);
        Tocar(Parado);
    }

    /// <summary>Anda até x (no máximo por "limite" segundos). Longe demais, vai de salto.</summary>
    IEnumerator IrPara(float x, float limite = 2.5f)
    {
        x = Mathf.Clamp(x, xMin + 1.5f, xMax - 1.5f);
        float dist = Mathf.Abs(x - transform.position.x);
        if (dist > velocidadeAndando * limite)
        {
            yield return SaltarPara(new Vector3(x, chaoY, 0f), 0.8f, 2.5f);
            yield break;
        }
        while (Mathf.Abs(x - transform.position.x) > 0.05f)
        {
            Virar(x - transform.position.x, false);
            Manter(Caminhar, velocidadeAndando * 1.1f);
            var p = transform.position;
            p.x = Mathf.MoveTowards(p.x, x, velocidadeAndando * Time.deltaTime);
            transform.position = p;
            yield return null;
        }
        Tocar(Parado);
    }

    /// <summary>Persegue a Kat andando até ela ficar ao alcance de um golpe (ou até cansar).</summary>
    IEnumerator Aproximar(float alcance, float limite)
    {
        float t = 0f;
        while (t < limite && Mathf.Abs(Kat.Pos.x - transform.position.x) > alcance)
        {
            t += Time.deltaTime;
            float dir = Mathf.Sign(Kat.Pos.x - transform.position.x);
            Virar(dir, false);
            var p = transform.position;
            float x = Mathf.Clamp(p.x + dir * velocidadeAndando * Time.deltaTime, xMin + 1.5f, xMax - 1.5f);
            if (Mathf.Approximately(x, p.x)) break;
            Manter(Caminhar, velocidadeAndando * 1.1f);
            p.x = x;
            transform.position = p;
            yield return null;
        }
        Virar(Mathf.Sign(Kat.Pos.x - transform.position.x), false);
        if (estado == Caminhar) Tocar(Parado);
    }

    /// <summary>Retângulo no chão à frente dele, de "perto" até "longe".</summary>
    Rect AFrente(float dir, float perto, float longe, float altura)
    {
        float x = transform.position.x;
        return dir > 0f ? new Rect(x + perto, chaoY, longe - perto, altura) : new Rect(x - longe, chaoY, longe - perto, altura);
    }

    IEnumerator Avisar(Rect faixa, float duracao)
    {
        var aviso = Aviso(new Rect(faixa.x, chaoY + 0.02f, faixa.width, 0.25f), new Color(0.9f, 0.2f, 0.25f, 0.6f));
        temporarios.Add(aviso.gameObject);
        float t = 0f;
        while (t < duracao) { t += Time.deltaTime; aviso.color = new Color(0.9f, 0.2f, 0.25f, 0.3f + Mathf.PingPong(t * 3f, 0.5f)); yield return null; }
        Destroy(aviso.gameObject);
    }

    IEnumerator Ciclo(float espera = 0.5f)
    {
        yield return new WaitForSeconds(espera);
        if (transform.position.y > chaoY + 0.1f)
            yield return SaltarPara(new Vector3(Kat.Pos.x < Centro ? xMax - 2f : xMin + 2f, chaoY, 0f), 0.7f, 2f);
        if (etapa == 3)
        {
            GarantirPombos();
            yield return new WaitForSeconds(0.9f); // termina o gesto de chamar antes de atacar
        }
        while (true)
        {
            if (etapa == 1)
            {
                yield return Golpear();
                yield return Golpear();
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
                yield return Golpear();
                yield return ChuvaDePapelada(2.5f);
                GarantirPombos();
                yield return CadeiraGiratoria();
                yield return Tonto(3f); // além do carimbo, a cadeira também deixa ele tonto
            }
        }
    }

    /// <summary>Chega perto e escolhe: soco se a Kat estiver colada, senão gravata-chicote.</summary>
    IEnumerator Golpear()
    {
        yield return Aproximar(alcanceChicote - 0.5f, 2.5f);
        // cansou de andar e ela continua longe: salta para perto, senão o golpe acertaria o vazio
        float falta = Kat.Pos.x - transform.position.x;
        if (Mathf.Abs(falta) > alcanceChicote)
        {
            float x = Mathf.Clamp(Kat.Pos.x - Mathf.Sign(falta) * (alcanceChicote - 0.7f), xMin + 1.5f, xMax - 1.5f);
            yield return SaltarPara(new Vector3(x, chaoY, 0f), 0.8f, 2.5f);
            Virar(Mathf.Sign(Kat.Pos.x - transform.position.x), false);
        }
        if (Mathf.Abs(Kat.Pos.x - transform.position.x) < distanciaSoco) yield return Soco();
        else yield return GravataChicote();
    }

    IEnumerator Soco()
    {
        float dir = Mathf.Sign(Kat.Pos.x - transform.position.x);
        Virar(dir, false);
        var zona = AFrente(dir, 0.3f, alcanceSoco, 2f);
        Som.Tocar("tsc", 0.9f);
        // puxa o braço devagar (0,65 s de aviso) e solta
        Tocar(SocoAnim, 0.45f * 0.778f / 0.65f);
        yield return Avisar(zona, 0.65f);
        if (anim != null) anim.speed = 1f;
        Som.Tocar("whoosh", 0.9f);
        float t = 0f;
        while (t < 0.18f) { t += Time.deltaTime; DanoContato(zona); yield return null; }
        yield return new WaitForSeconds(0.6f);
    }

    IEnumerator GravataChicote()
    {
        float dir = Mathf.Sign(Kat.Pos.x - transform.position.x);
        Virar(dir, false);
        var zona = AFrente(dir, 0.4f, alcanceChicote, alturaChicote);
        Som.Tocar("tsc", 0.8f);
        // recua o corpo enquanto a faixa vermelha avisa; a gravata estala quando o aviso acaba
        Tocar(Chicote, 0.4f / 0.8f);
        yield return Avisar(zona, 0.8f);
        if (anim != null) anim.speed = 1f;
        Som.Tocar("carimbo", 0.7f);
        CameraKat.Tremer(0.12f, 0.15f);
        float t = 0f;
        while (t < 0.3f) { t += Time.deltaTime; DanoContato(zona); yield return null; }
        yield return new WaitForSeconds(0.6f);
    }

    IEnumerator CadeiraGiratoria()
    {
        float destino = transform.position.x < Centro ? xMax - 1.5f : xMin + 1.5f;
        Efeitos.Texto(transform.position + Vector3.up * 3.6f, "Reunião!", Color.white, 40f, 0.8f);
        Som.Tocar("whoosh", 0.7f);
        // senta e começa a girar no lugar; sentado ele fica baixo, dá para pular por cima
        Virar(-1f, false);
        Efeitos.Fumaca(transform.position + Vector3.up * 0.4f);
        fatorAltura = 0.5f;
        Tocar(CadeiraGira, 0.6f);
        yield return new WaitForSeconds(0.5f);
        if (anim != null) anim.speed = 1.2f;
        perigoso = true;
        while (Mathf.Abs(transform.position.x - destino) > 0.05f)
        {
            var p = transform.position;
            p.x = Mathf.MoveTowards(p.x, destino, 8f * Time.deltaTime);
            transform.position = p;
            yield return null;
        }
        perigoso = false;
        EmPe();
        Tocar(Parado);
    }

    /// <summary>Depois da cadeira ele fica tonto no chão, onde parou (fácil de alcançar com pisão, soco ou chute).</summary>
    IEnumerator TontoNaMesa(float duracao)
    {
        yield return Tonto(duracao);
        yield return SaltarPara(new Vector3(Kat.Pos.x < Centro ? xMax - 2f : xMin + 2f, chaoY, 0f), 0.7f, 2f);
    }

    IEnumerator Tonto(float duracao)
    {
        tonto = true;
        Tocar(TontoAnim);
        Efeitos.Texto(transform.position + Vector3.up * 3.6f, "Ui... tonto...", Arte.Amarelo, 40f, 1.2f);
        float t = 0f;
        while (t < duracao && tonto)
        {
            t += Time.deltaTime;
            yield return null;
        }
        tonto = false;
        Tocar(Parado);
    }

    IEnumerator ChuvaDePapelada(float duracao)
    {
        Efeitos.Texto(transform.position + Vector3.up * 3.6f, "Papelada!", Color.white, 40f, 0.8f);
        Virar(Mathf.Sign(Kat.Pos.x - transform.position.x), false);
        Tocar(Chamar);
        float t = 0f;
        while (t < duracao)
        {
            if (t >= 0.9f) Manter(Bravo);
            t += 0.3f;
            var cam = Camera.main.transform.position;
            var p = Projetil.Criar("folha", new Vector2(Random.Range(xMin + 0.5f, xMax - 0.5f), cam.y + 6.5f),
                new Vector2(0f, -2.4f), 0.45f, 90f, 0f, transform.parent);
            p.ziguezague = 0.8f;
            p.vida = 6f;
            yield return new WaitForSeconds(0.3f);
        }
        Tocar(Parado);
    }

    IEnumerator Grampeador()
    {
        // ele fica do outro lado do meio, na distância em que a gravata esticada alcança o grampeador
        bool esquerda = Kat.Pos.x < Centro;
        yield return IrPara(esquerda ? Centro + 1.05f : Centro - 1.05f);
        if (Kat.Pos.x < Centro != esquerda)
        {
            esquerda = !esquerda;
            yield return IrPara(esquerda ? Centro + 1.05f : Centro - 1.05f);
        }
        Virar(esquerda ? -1f : 1f, false);
        Tocar(Chamar);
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
        s.flipX = !esquerda; // o lado que abre fica sempre virado para o Barão
        float esc = metade.width / s.sprite.bounds.size.x;
        go.transform.localScale = new Vector3(esc, esc, 1f);
        var alto = new Vector3(metade.center.x, chaoY + 7f, 0f);
        var baixo = new Vector3(metade.center.x, chaoY - s.sprite.bounds.min.y * esc, 0f); // a base encosta no chão
        t = 0f;
        while (t < 0.18f) { t += Time.deltaTime; go.transform.position = Vector3.Lerp(alto, baixo, t / 0.18f); yield return null; }
        Som.Tocar("carimbo", 0.5f);
        CameraKat.Tremer(0.2f, 0.25f);
        t = 0f;
        while (t < 0.2f) { t += Time.deltaTime; DanoContato(metade); yield return null; }

        // gravata presa: 2 s para bater nela
        float gx = esquerda ? metade.xMax - 1f : metade.xMin + 1f;
        alvoGravata = new Rect(gx - 0.5f, chaoY, 1f, 2.2f);
        Tocar(GravataPresa);
        Efeitos.Texto(new Vector3(gx, chaoY + 3f, 0f), "Gravata presa! Bata nele!", Arte.Amarelo, 40f, 1.5f);
        gravataPresa = true;
        t = 0f;
        while (t < 3f && gravataPresa) { t += Time.deltaTime; yield return null; }
        gravataPresa = false;
        Tocar(Parado);
        LimparTemporarios();
        yield return new WaitForSeconds(0.6f);
    }

    // ---- etapa 3: pombos e carimbos

    void GarantirPombos()
    {
        pombos.RemoveAll(p => p == null || p.Derrotado);
        if (pombos.Count < 2 && prefabPombo != null) Tocar(Chamar);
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
            perigoso = false;
            gravataPresa = false;
            EmPe();
            luta = StartCoroutine(TontoDoCarimbo());
        };
        Som.Tocar("whoosh");
    }

    IEnumerator TontoDoCarimbo()
    {
        if (transform.position.y > chaoY + 0.1f)
            yield return SaltarPara(new Vector3(transform.position.x, chaoY, 0f), 0.4f, 0.5f);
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
        yield return new WaitForSeconds(0.65f); // termina a animação de dano
        yield return SaltarPara(new Vector3(Centro + 2.5f, chaoY, 0f), 0.6f, 1.5f);
        Virar(-1f, false);
        yield return new WaitForSeconds(0.6f);
        if (aoVencer != null) aoVencer.Executar();
    }

    /// <summary>Para o Roteiro (Chamar Evento): começa a transformação em Tito.</summary>
    public void ComecarVirarTito() => StartCoroutine(VirarTito());

    /// <summary>Final: a gravata voa no espirro e ele vira o Tito (encolhe um pouco e ronrona).</summary>
    public IEnumerator VirarTito()
    {
        ronronando = true;
        if (!espirrou) { Tocar(Espirro); yield return new WaitForSecondsRealtime(1.4f); }
        Tocar(Ronronar);
        Efeitos.Coracoes(transform.position + Vector3.up * 2f, 14, 3f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime; // a conversa está aberta (jogo pausado)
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
        EmPe();
        Tocar(Parado);
        if (sr != null) sr.color = Color.white;
        Vida = Vida > 6 ? 9 : Vida > 3 ? 6 : 3;
        transform.position = new Vector3(xMax - 2f, chaoY, 0f);
        if (Lutando) Comecar();
    }
}
