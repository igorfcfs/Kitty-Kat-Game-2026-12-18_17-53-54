using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controle da Kat: anda, soca, chuta, recebe dano e morre.
/// Teclado: A/D ou setas = andar, J ou Z = soco, K ou X = chute, R = recomeçar depois de morrer.
/// Controle: analógico/direcional = andar, botão Oeste = soco, botão Sul = chute, Start = recomeçar.
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class KatController : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 3f;
    public float limiteEsquerdo = -7.5f;
    public float limiteDireito = 7.5f;

    [Tooltip("Marque se os sprites originais olham para a esquerda.")]
    public bool spritesOlhamParaEsquerda = false;

    [Header("Vida")]
    public int vidaMaxima = 3;
    public float tempoInvulneravel = 1.2f;
    public float forcaEmpurrao = 1.2f;

    [Header("Golpe")]
    [Tooltip("Trecho da animação de soco/chute (0 a 1) em que o golpe acerta.")]
    public Vector2 janelaDoGolpe = new Vector2(0.25f, 0.85f);

    public int Vida { get; private set; }
    public int Estrelas { get; private set; }
    public bool Morta { get; private set; }
    public bool OlhandoDireita { get; private set; } = true;
    /// <summary>Muda a cada soco ou chute, para o inimigo levar só um acerto por golpe.</summary>
    public int GolpeId { get; private set; }
    public bool GolpeAtivo { get; private set; }

    static readonly int SpeedParam = Animator.StringToHash("Speed");
    static readonly int PunchParam = Animator.StringToHash("Punch");
    static readonly int KickParam = Animator.StringToHash("Kick");
    static readonly int HurtParam = Animator.StringToHash("Hurt");
    static readonly int DieParam = Animator.StringToHash("Die");

    Animator anim;
    SpriteRenderer sr;
    Vector3 posicaoInicial;
    float invulneravelAte;
    float empurraoRestante;
    float empurraoDirecao;

    void Awake()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        posicaoInicial = transform.position;
        Vida = vidaMaxima;
    }

    void Update()
    {
        if (Morta)
        {
            var k = Keyboard.current;
            var g = Gamepad.current;
            if ((k != null && k.rKey.wasPressedThisFrame) || (g != null && g.startButton.wasPressedThisFrame))
                Recomecar();
            return;
        }

        float x = 0f;
        bool socar = false, chutar = false;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            socar |= kb.jKey.wasPressedThisFrame || kb.zKey.wasPressedThisFrame;
            chutar |= kb.kKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame;
        }

        var gp = Gamepad.current;
        if (gp != null)
        {
            float stick = gp.leftStick.x.ReadValue() + gp.dpad.x.ReadValue();
            if (Mathf.Abs(stick) > 0.2f) x = Mathf.Sign(stick);
            socar |= gp.buttonWest.wasPressedThisFrame;
            chutar |= gp.buttonSouth.wasPressedThisFrame;
        }

        var estado = anim.GetCurrentAnimatorStateInfo(0);
        bool machucada = estado.IsName("Hurt") || empurraoRestante > 0f;
        bool atacando = EstaAtacando(estado);

        GolpeAtivo = (estado.IsName("Punch") || estado.IsName("Kick")) && !anim.IsInTransition(0) &&
                     estado.normalizedTime >= janelaDoGolpe.x && estado.normalizedTime <= janelaDoGolpe.y;

        if (!atacando && !machucada)
        {
            if (socar) { anim.SetTrigger(PunchParam); GolpeId++; atacando = true; }
            else if (chutar) { anim.SetTrigger(KickParam); GolpeId++; atacando = true; }
        }

        if (atacando || machucada) x = 0f;

        var p = transform.position;
        if (empurraoRestante > 0f)
        {
            float passo = Mathf.Min(empurraoRestante, forcaEmpurrao * 6f * Time.deltaTime);
            p.x += empurraoDirecao * passo;
            empurraoRestante -= passo;
        }
        if (x != 0f)
        {
            p.x += x * velocidade * Time.deltaTime;
            OlhandoDireita = x > 0f;
            sr.flipX = spritesOlhamParaEsquerda ? OlhandoDireita : !OlhandoDireita;
        }
        p.x = Mathf.Clamp(p.x, limiteEsquerdo, limiteDireito);
        transform.position = p;

        anim.SetFloat(SpeedParam, Mathf.Abs(x));

        // Pisca enquanto está invulnerável.
        var c = sr.color;
        c.a = Time.time < invulneravelAte ? (Mathf.Repeat(Time.time * 12f, 1f) < 0.5f ? 0.35f : 1f) : 1f;
        sr.color = c;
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

    /// <summary>Chamado pelos inimigos. origemX = posição de quem bateu.</summary>
    public void ReceberDano(int dano, float origemX)
    {
        if (Morta || Time.time < invulneravelAte) return;

        Vida = Mathf.Max(0, Vida - dano);
        anim.ResetTrigger(PunchParam);
        anim.ResetTrigger(KickParam);
        GolpeAtivo = false;

        if (Vida == 0)
        {
            Morta = true;
            anim.SetFloat(SpeedParam, 0f);
            anim.SetTrigger(DieParam);
            var c = sr.color; c.a = 1f; sr.color = c;
            return;
        }

        invulneravelAte = Time.time + tempoInvulneravel;
        empurraoDirecao = transform.position.x >= origemX ? 1f : -1f;
        empurraoRestante = forcaEmpurrao;
        anim.SetTrigger(HurtParam);
    }

    public void Curar(int quantidade)
    {
        if (Morta) return;
        Vida = Mathf.Min(vidaMaxima, Vida + quantidade);
    }

    public void GanharEstrela() => Estrelas++;

    void Recomecar()
    {
        Morta = false;
        Vida = vidaMaxima;
        Estrelas = 0;
        empurraoRestante = 0f;
        invulneravelAte = Time.time + tempoInvulneravel;
        transform.position = posicaoInicial;
        OlhandoDireita = true;
        sr.flipX = spritesOlhamParaEsquerda;
        anim.Rebind();
        anim.Update(0f);
        foreach (var inimigo in FindObjectsByType<InimigoSlime>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            inimigo.Reiniciar();
    }
}
