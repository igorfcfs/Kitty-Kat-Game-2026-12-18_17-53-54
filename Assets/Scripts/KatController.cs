using UnityEngine;

/// <summary>
/// Kat: anda, pula (com tempo de coyote, buffer e pulo variável), pisa em inimigos, soca (Seis Golpes,
/// o 3º soco seguido é a patinha de energia), dá chute voador (no chão avança, no ar desce na diagonal),
/// recebe dano, cai em buracos e tira "soneca".
/// Colisão própria por retângulos contra <see cref="Solido"/>; a origem do objeto fica nos pés.
/// O desenho fica no filho "Visual" (SpriteRenderer + Animator) para o squash &amp; stretch não mexer na colisão.
/// </summary>
public class KatController : MonoBehaviour
{
    public enum Golpe { Nenhum, Soco, SocoForte, Chute }

    [Header("Movimento (roteiro 8.2)")]
    public float velocidade = 7f;
    [Tooltip("Aceleração: 0,08 s até a velocidade máxima.")]
    public float aceleracao = 90f;

    [Header("Pulo (roteiro 8.3)")]
    public float alturaMaxima = 3.5f;
    public float tempoAteTopo = 0.42f;
    public float multGravidadeQueda = 1.8f;
    [Tooltip("Gravidade extra quando solta o botão subindo (dá a altura mínima de ~1,4).")]
    public float multGravidadeSoltou = 2.5f;
    public float tempoCoyote = 0.10f;
    public float bufferPulo = 0.12f;

    [Header("Corpo")]
    public float largura = 0.7f;
    public float altura = 1.45f;
    public float escalaVisual = 0.33f;

    [Header("Vida (roteiro 8.7)")]
    public float tempoInvulneravel = 1.5f;

    [Header("Golpe")]
    public Vector2 janelaDoGolpe = new Vector2(0.25f, 0.85f);
    [Tooltip("Até onde o soco chega, medido a partir do centro da Kat.")]
    public float alcanceSoco = 1.7f;
    public float alcanceSocoForte = 2.3f;
    public float alcanceChute = 1.9f;

    // ---- estado público (lido por inimigos, HUD e Jogo)
    public Vector2 Vel;
    public bool NoChao { get; private set; }
    public int Vida { get; private set; }
    public int VidaMaxima { get; private set; } = 3;
    public bool Morta { get; private set; }
    public bool Comemorando { get; private set; }
    public bool OlhandoDireita { get; private set; } = true;
    public int GolpeId { get; private set; }
    public bool GolpeAtivo { get; private set; }
    public Golpe TipoGolpe { get; private set; }
    public int DanoGolpe => TipoGolpe == Golpe.Soco ? 1 : 2;
    public bool Invulneravel => Time.time < invulneravelAte || Comemorando;
    public Vector2 Pos => transform.position;
    public Rect Area => new Rect(transform.position.x - largura * 0.5f, transform.position.y, largura, altura);
    public bool NoAr => !NoChao;

    /// <summary>Área do soco/chute, na frente da Kat.</summary>
    public Rect AreaGolpe
    {
        get
        {
            float alcance = TipoGolpe == Golpe.SocoForte ? alcanceSocoForte : TipoGolpe == Golpe.Chute ? alcanceChute : alcanceSoco;
            float x = OlhandoDireita ? transform.position.x - 0.1f : transform.position.x + 0.1f - alcance;
            return new Rect(x, transform.position.y + 0.1f, alcance, altura);
        }
    }

    [HideInInspector] public float limiteEsquerdo = -1000f, limiteDireito = 1000f, alturaMorte = -12f;
    [HideInInspector] public Vector3 ultimoSeguro;

    [Header("Tutorial")]
    [Tooltip("Texto que aparece no primeiro pisão da fase (ex.: \"Boing!\" na Fase 1). Vazio = nada.")]
    public string textoNoPrimeiroPisao = "";

    Transform visual;
    SpriteRenderer sr;
    Animator anim;
    KatArt arte;
    Solido chao;
    float gravidade, velPulo;
    float coyoteAte, bufferAte, invulneravelAte, machucadaAte, ignorarMaoUnicaAte, suspensaAte, chuteProntoEm;
    float ultimoSoco, avancoRestante;
    int comboSoco, comboPisao;
    float aterrissouEm = -1f, pulouEm = -1f;
    Vector2 escalaSquash = Vector2.one;
    bool estavaNoChao = true;

    static readonly int SpeedParam = Animator.StringToHash("Speed");
    static readonly int NoArParam = Animator.StringToHash("NoAr");
    static readonly int PunchParam = Animator.StringToHash("Punch");
    static readonly int KickParam = Animator.StringToHash("Kick");
    static readonly int HurtParam = Animator.StringToHash("Hurt");
    static readonly int DieParam = Animator.StringToHash("Die");
    static readonly int ComemorarParam = Animator.StringToHash("Comemorar");

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        visual = sr.transform;
        arte = Arte.Dados;
        // h = v²/2g e t = v/g  =>  g = 2h/t², v = g·t
        gravidade = 2f * alturaMaxima / (tempoAteTopo * tempoAteTopo);
        velPulo = gravidade * tempoAteTopo;
        VidaMaxima = Progresso.ModoAjudinha ? 5 : 3;
        Vida = VidaMaxima;
        ultimoSeguro = transform.position;
        visual.localScale = Vector3.one * escalaVisual;
        if (Progresso.KatDourada) sr.color = new Color(1f, 0.93f, 0.65f);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        if (Morta || Comemorando)
        {
            Vel.x = 0f;
            AplicarGravidade(dt, false);
            Mover(dt);
            anim.SetFloat(SpeedParam, 0f);
            anim.SetBool(NoArParam, false);
            return;
        }

        bool controle = GerenteFase.PodeControlar;
        float x = controle ? Entrada.Horizontal : 0f;
        bool pular = controle && Entrada.PularApertou;
        bool segurando = controle && Entrada.PularSegurado;
        bool socar = controle && Entrada.SocoApertou;
        bool chutar = controle && Entrada.ChuteApertou;

        var estado = anim.GetCurrentAnimatorStateInfo(0);
        bool atacando = EstaAtacando(estado);
        bool machucada = Time.time < machucadaAte;

        GolpeAtivo = (estado.IsName("Punch") || estado.IsName("Kick")) && !anim.IsInTransition(0) &&
                     estado.normalizedTime >= janelaDoGolpe.x && estado.normalizedTime <= janelaDoGolpe.y;

        // ---------------- golpes
        if (!atacando && !machucada)
        {
            if (socar)
            {
                comboSoco = Time.time - ultimoSoco < 0.9f ? comboSoco + 1 : 1;
                ultimoSoco = Time.time;
                TipoGolpe = comboSoco % 3 == 0 ? Golpe.SocoForte : Golpe.Soco;
                anim.SetTrigger(PunchParam);
                GolpeId++;
                atacando = true;
                Som.Tocar(TipoGolpe == Golpe.SocoForte ? "forte" : "pa", TipoGolpe == Golpe.SocoForte ? 1f : 1.2f, 0.7f);
                if (TipoGolpe == Golpe.SocoForte) CameraKat.Tremer(0.1f, 0.15f);
                if (!NoChao) suspensaAte = Time.time + 0.1f; // no ar o soco "segura" o pulo
            }
            else if (chutar && Time.time >= chuteProntoEm)
            {
                TipoGolpe = Golpe.Chute;
                anim.SetTrigger(KickParam);
                GolpeId++;
                atacando = true;
                chuteProntoEm = Time.time + 0.4f;
                Som.Tocar("whoosh", 1.3f, 0.8f);
                if (NoChao) avancoRestante = 1f;
                else { Vel.y = Mathf.Min(Vel.y, 0f) - 5f; Vel.x = (OlhandoDireita ? 1f : -1f) * velocidade; }
            }
        }

        // ---------------- pulo (buffer + coyote)
        if (pular) bufferAte = Time.time + bufferPulo;
        if (NoChao) coyoteAte = Time.time + tempoCoyote;

        if (Time.time < bufferAte && Time.time < coyoteAte && !machucada && !(atacando && NoChao))
        {
            bufferAte = 0f;
            coyoteAte = 0f;
            if (Entrada.BaixoSegurado && chao != null && chao.tipo == Solido.Tipo.MaoUnica)
            {
                ignorarMaoUnicaAte = Time.time + 0.25f; // ▼ + pular desce da plataforma
                NoChao = false;
            }
            else
            {
                Pular(1f);
            }
        }

        // ---------------- andar
        if (atacando && NoChao) x = 0f;
        if (!machucada)
        {
            if (avancoRestante > 0f)
            {
                float passo = Mathf.Min(avancoRestante, 6f * dt);
                Vel.x = (OlhandoDireita ? 1f : -1f) * 6f;
                avancoRestante -= passo;
            }
            else
            {
                Vel.x = Mathf.MoveTowards(Vel.x, x * velocidade, aceleracao * dt);
            }
            if (x != 0f && !(atacando && !NoChao)) OlhandoDireita = x > 0f;
        }

        AplicarGravidade(dt, segurando);
        Mover(dt);

        anim.SetFloat(SpeedParam, NoChao ? Mathf.Abs(x) : 0f);
        anim.SetBool(NoArParam, !NoChao);
    }

    void AplicarGravidade(float dt, bool segurando)
    {
        if (Time.time < suspensaAte) { Vel.y = Mathf.Max(Vel.y, 0f); return; }
        float g = gravidade;
        if (Vel.y < 0f) g *= multGravidadeQueda;
        else if (!segurando && !Morta) g *= multGravidadeSoltou;
        Vel.y = Mathf.Max(Vel.y - g * dt, -24f);
    }

    void Pular(float forca)
    {
        Vel.y = velPulo * forca;
        NoChao = false;
        pulouEm = Time.time;
        escalaSquash = new Vector2(1.15f, 0.85f);
        Som.Tocar("pulo");
        Efeitos.Coracoes(transform.position + Vector3.up * 0.2f, 2, 1.5f);
    }

    // ------------------------------------------------------------------ colisão

    void Mover(float dt)
    {
        Vector2 p = transform.position;

        if (NoChao && chao != null && chao.Ativo) p += chao.Delta;

        float esteira = NoChao && chao != null ? chao.esteira : 0f;
        p.x = MoverX(p, (Vel.x + esteira) * dt);
        p.x = Mathf.Clamp(p.x, limiteEsquerdo, limiteDireito);

        bool antes = NoChao;
        p.y = MoverY(p, Vel.y * dt, out var novoChao, out bool bateuCabeca);
        if (bateuCabeca) Vel.y = Mathf.Min(Vel.y, 0f);

        if (novoChao != null)
        {
            if (!antes && Vel.y < -4f && Time.time - pulouEm > 0.1f)
            {
                escalaSquash = new Vector2(1.2f, 0.8f);
                aterrissouEm = Time.time;
                Efeitos.Poeira(p);
            }
            Vel.y = 0f;
            NoChao = true;
            chao = novoChao;
            comboPisao = 0;
            chao.Pisado();
            if (chao.mola > 0f)
            {
                Pular(chao.mola);
                Som.Tocar("boing", 1.2f);
                escalaSquash = new Vector2(0.8f, 1.25f);
            }
            else if (chao.deslocamento == Vector2.zero && !chao.cai && !chao.elevador && chao.esteira == 0f)
            {
                var a = chao.Area;
                if (p.x > a.xMin + 0.5f && p.x < a.xMax - 0.5f) ultimoSeguro = p;
            }
        }
        else
        {
            NoChao = false;
            chao = null;
        }

        transform.position = new Vector3(p.x, p.y, 0f);

        if (p.y < alturaMorte) CairNoBuraco();
    }

    float MoverX(Vector2 p, float dx)
    {
        if (dx == 0f) return p.x;
        float baixo = p.y + 0.05f, cima = p.y + altura - 0.05f;
        float meia = largura * 0.5f;
        foreach (var s in Solido.Todos)
        {
            if (!s.Ativo || s.tipo != Solido.Tipo.Solido) continue;
            var r = s.Area;
            if (r.yMax <= baixo || r.yMin >= cima) continue;
            if (dx > 0f)
            {
                float borda = p.x + meia;
                if (borda <= r.xMin + 0.01f && borda + dx > r.xMin) { dx = r.xMin - borda - 0.001f; Vel.x = 0f; }
            }
            else
            {
                float borda = p.x - meia;
                if (borda >= r.xMax - 0.01f && borda + dx < r.xMax) { dx = r.xMax - borda + 0.001f; Vel.x = 0f; }
            }
        }
        return p.x + dx;
    }

    float MoverY(Vector2 p, float dy, out Solido novoChao, out bool bateuCabeca)
    {
        novoChao = null;
        bateuCabeca = false;
        float meia = largura * 0.5f - 0.03f;
        bool ignorarMao = Time.time < ignorarMaoUnicaAte;

        if (dy <= 0f)
        {
            float melhor = float.NegativeInfinity;
            foreach (var s in Solido.Todos)
            {
                if (!s.Ativo) continue;
                if (s.tipo == Solido.Tipo.MaoUnica && ignorarMao) continue;
                var r = s.Area;
                if (r.xMax <= p.x - meia || r.xMin >= p.x + meia) continue;
                float topo = r.yMax;
                if (p.y >= topo - 0.06f && p.y + dy <= topo && topo > melhor)
                {
                    melhor = topo;
                    novoChao = s;
                }
            }
            return novoChao != null ? melhor : p.y + dy;
        }

        float cabeca = p.y + altura;
        foreach (var s in Solido.Todos)
        {
            if (!s.Ativo || s.tipo != Solido.Tipo.Solido) continue;
            var r = s.Area;
            if (r.xMax <= p.x - meia || r.xMin >= p.x + meia) continue;
            if (cabeca <= r.yMin + 0.05f && cabeca + dy > r.yMin)
            {
                dy = Mathf.Max(0f, r.yMin - cabeca - 0.001f);
                bateuCabeca = true;
            }
        }
        return p.y + dy;
    }

    void CairNoBuraco()
    {
        if (Morta) return;
        if (!Progresso.ModoAjudinha)
        {
            Vida = Mathf.Max(0, Vida - 1);
            Som.Tocar("miau");
        }
        if (Vida <= 0) { transform.position = ultimoSeguro; Morrer(); return; }
        transform.position = ultimoSeguro;
        Vel = Vector2.zero;
        invulneravelAte = Time.time + tempoInvulneravel;
        Efeitos.Coracoes(ultimoSeguro + Vector3.up, 4);
    }

    // ------------------------------------------------------------------ interações

    /// <summary>Pisão: inimigo chama quando a Kat cai em cima dele (roteiro 8.4).</summary>
    public void Quicar()
    {
        Vel.y = velPulo * (Entrada.PularSegurado ? 1f : 0.77f); // 60% da altura; segurando = 100%
        NoChao = false;
        pulouEm = Time.time;
        escalaSquash = new Vector2(0.85f, 1.2f);
        comboPisao++;
        int[] bonus = { 1, 2, 3, 5, 8 };
        int ganho = bonus[Mathf.Min(comboPisao, bonus.Length) - 1];
        GerenteFase.I?.GanharEstrelas(ganho);
        Som.Tocar("boing");
        Effects();
        if (comboPisao >= 3) Efeitos.Texto(transform.position + Vector3.up * 2.2f, "Super Fofa!", Arte.Rosa, 56f, 1.2f);
        if (!string.IsNullOrEmpty(textoNoPrimeiroPisao))
        {
            Efeitos.Texto(transform.position + Vector3.up * 2.3f, textoNoPrimeiroPisao, Arte.Rosa, 52f, 1f);
            textoNoPrimeiroPisao = "";
        }
    }

    void Effects()
    {
        Efeitos.Estrelinhas(transform.position, 5);
        Efeitos.HitStop(0.05f);
    }

    /// <summary>Chute no ar que acerta quica como um pisão.</summary>
    public void QuicarDoChute()
    {
        if (NoChao) return;
        Vel.y = velPulo * 0.7f;
        pulouEm = Time.time;
    }

    /// <summary>Chamado pelos inimigos. origemX = posição de quem bateu.</summary>
    public void ReceberDano(int dano, float origemX)
    {
        if (Morta || Invulneravel) return;

        Vida = Mathf.Max(0, Vida - dano);
        anim.ResetTrigger(PunchParam);
        anim.ResetTrigger(KickParam);
        GolpeAtivo = false;
        Som.Tocar("miau");
        Efeitos.Estrelinhas(transform.position + Vector3.up, 4, 3f);
        CameraKat.Tremer(0.12f, 0.12f);

        if (Vida == 0) { Morrer(); return; }

        invulneravelAte = Time.time + tempoInvulneravel;
        machucadaAte = Time.time + 0.35f;
        float dir = transform.position.x >= origemX ? 1f : -1f;
        Vel = new Vector2(dir * 6f, 7f);
        NoChao = false;
        avancoRestante = 0f;
        anim.SetTrigger(HurtParam);
    }

    void Morrer()
    {
        Morta = true;
        Vel = Vector2.zero;
        anim.SetFloat(SpeedParam, 0f);
        anim.SetTrigger(DieParam);
        var c = sr.color; c.a = 1f; sr.color = c;
        GerenteFase.I?.KatDormiu();
    }

    public void Curar(int quantidade)
    {
        if (Morta) return;
        Vida = Mathf.Min(VidaMaxima, Vida + quantidade);
    }

    /// <summary>Coração extra (a cada 100 estrelas), até 5.</summary>
    public void GanharCoracaoExtra()
    {
        if (VidaMaxima < 5) VidaMaxima++;
        Vida = VidaMaxima;
    }

    public void Comemorar()
    {
        Comemorando = true;
        Vel.x = 0f;
        anim.SetTrigger(ComemorarParam);
    }

    /// <summary>Volta ao último checkpoint com os corações cheios (vidas infinitas).</summary>
    public void Reviver(Vector3 pos)
    {
        Morta = false;
        Comemorando = false;
        Vida = VidaMaxima;
        Vel = Vector2.zero;
        avancoRestante = 0f;
        transform.position = pos;
        ultimoSeguro = pos;
        invulneravelAte = Time.time + tempoInvulneravel;
        OlhandoDireita = true;
        anim.Rebind();
        anim.Update(0f);
    }

    /// <summary>Para cenas: tira o controle e a deixa parada (usado por cutscenes dentro da fase).</summary>
    public void Parar()
    {
        Vel.x = 0f;
        avancoRestante = 0f;
    }

    bool EstaAtacando(AnimatorStateInfo atual)
    {
        if (atual.IsName("Punch") || atual.IsName("Kick")) return true;
        if (anim.IsInTransition(0))
        {
            var prox = anim.GetNextAnimatorStateInfo(0);
            if (prox.IsName("Punch") || prox.IsName("Kick")) return true;
        }
        return false;
    }

    // ------------------------------------------------------------------ visual

    void LateUpdate()
    {
        if (sr == null) return;
        var estado = anim.GetCurrentAnimatorStateInfo(0);

        // Pulo com a Cartela de Amor: o quadro vem da velocidade vertical (roteiro 9.2).
        float rot = 0f;
        Vector2 alvo = Vector2.one;
        if (!Morta && !Comemorando && !NoChao && estado.IsName("Jump") && arte.amor != null && arte.amor.Length >= 6)
        {
            if (Vel.y > 4f) { sr.sprite = arte.amor[3]; alvo = new Vector2(0.9f, 1.1f); }       // subida
            else if (Vel.y > -4f) { sr.sprite = arte.amor[4]; rot = Mathf.Sin(Time.time * 18f) * 5f; } // topo
            else { sr.sprite = arte.amor[5]; alvo = new Vector2(0.95f, 1.05f); }                   // queda
        }
        else if (NoChao && Time.time - aterrissouEm < 0.08f && arte.amor != null && arte.amor.Length > 0 &&
                 (estado.IsName("Idle") || estado.IsName("Walk")))
        {
            sr.sprite = arte.amor[0]; // aterrissagem
        }

        escalaSquash = Vector2.MoveTowards(escalaSquash, alvo, Time.deltaTime * 2.5f);
        visual.localScale = new Vector3(escalaVisual * escalaSquash.x, escalaVisual * escalaSquash.y, 1f);
        visual.localRotation = Quaternion.Euler(0f, 0f, OlhandoDireita ? -rot : rot);
        sr.flipX = !OlhandoDireita;

        var c = sr.color;
        c.a = Time.time < invulneravelAte && !Morta ? (Mathf.Repeat(Time.time * 6f, 1f) < 0.5f ? 0.3f : 1f) : 1f;
        sr.color = c;
    }

    void OnDrawGizmosSelected()
    {
        var a = Area;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(a.center, a.size);
        Gizmos.color = Color.red;
        var g = AreaGolpe;
        Gizmos.DrawWireCube(g.center, g.size);
    }
}
