using UnityEngine;

/// <summary>
/// Cão-Gravata (segurança): patrulha. Ao ver a Kat, para 0,5 s ("Ei!") e corre em linha reta.
/// Pisar deixa tonto 2 s; depois soco ou chute. Pisar sozinho não derrota. Vida 2 (roteiro 7.1).
/// </summary>
public class CaoGravata : Inimigo
{
    public float velocidade = 1.2f;
    float alertaAte = -1f, correndoAte = -1f, tontoAte = -1f, descansoAte;
    float dirCorrida;

    protected override void Awake()
    {
        base.Awake();
        vidaMaxima = 2;
        Vida = 2;
        desenhoOlhaDireita = true;
    }

    bool Tonto => Time.time < tontoAte;

    protected override void Comportamento()
    {
        if (Tonto)
        {
            causaDanoAoEncostar = false;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 10f) * 6f);
            return;
        }
        causaDanoAoEncostar = true;
        transform.rotation = Quaternion.identity;
        if (sr.sprite != spriteBase) sr.sprite = spriteBase;

        if (Time.time < alertaAte) return;
        if (Time.time < correndoAte)
        {
            var p = transform.position;
            p.x += dirCorrida * 6f * Time.deltaTime;
            if (p.x <= esquerda || p.x >= direita) correndoAte = 0f;
            p.x = Mathf.Clamp(p.x, esquerda, direita);
            transform.position = p;
            return;
        }
        if (alertaAte > 0f) { alertaAte = -1f; correndoAte = Time.time + 1.6f; dirCorrida = LadoKat; Virar(dirCorrida); Som.Tocar("whoosh"); return; }

        bool viu = kat != null && DistanciaKat < 6f && Mathf.Abs(kat.Pos.y - transform.position.y) < 1.5f &&
                   Mathf.Sign(kat.Pos.x - transform.position.x) == direcao && Time.time > descansoAte;
        if (viu)
        {
            alertaAte = Time.time + 0.5f;
            descansoAte = Time.time + 3f;
            Efeitos.Texto(transform.position + Vector3.up * 1.8f, "Ei!", Arte.Vermelho, 48f, 0.6f);
            Som.Tocar("ei");
            return;
        }
        Patrulhar(velocidade);
    }

    protected override void Pisado()
    {
        tontoAte = Time.time + 2f;
        correndoAte = 0f;
        alertaAte = -1f;
        sr.sprite = Arte.S("cao_tonto");
        Efeitos.Estrelinhas(transform.position + Vector3.up * 1.5f, 3, 2f);
    }

    protected override void LevarGolpe(int dano, bool chute)
    {
        if (!Tonto) { Bloqueou(); return; }
        base.LevarGolpe(dano, chute);
    }

    public override void Reiniciar()
    {
        base.Reiniciar();
        tontoAte = alertaAte = correndoAte = -1f;
    }
}
