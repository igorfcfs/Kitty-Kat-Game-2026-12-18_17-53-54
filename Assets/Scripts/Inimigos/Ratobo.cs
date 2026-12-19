using UnityEngine;

/// <summary>
/// Ratobô: rato de corda com capacete. Anda e acelera quando vê a Kat.
/// Pisar só derruba o capacete na 1ª vez (2ª pisada derrota). Soco/chute: vida 2 (roteiro 7.1).
/// </summary>
public class Ratobo : Inimigo
{
    public float velocidade = 1.4f;
    bool comCapacete = true;

    protected override void Awake()
    {
        base.Awake();
        vidaMaxima = 2;
        Vida = 2;
        desenhoOlhaDireita = true;
    }

    protected override void Comportamento()
    {
        if (Time.time < atordoadoAte) return;
        bool viu = kat != null && DistanciaKat < 5f && Mathf.Abs(kat.Pos.y - transform.position.y) < 1.5f;
        if (viu) direcao = LadoKat;
        Patrulhar(viu ? velocidade * 2.2f : velocidade);
        // balança como brinquedo de corda
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 14f) * 4f);
    }

    protected override void Pisado()
    {
        if (comCapacete)
        {
            PerderCapacete();
            atordoadoAte = Time.time + 0.8f;
            return;
        }
        Dano(Vida);
    }

    protected override void LevarGolpe(int dano, bool chute)
    {
        if (chute && comCapacete) PerderCapacete();
        base.LevarGolpe(dano, chute);
    }

    void PerderCapacete()
    {
        comCapacete = false;
        sr.sprite = Arte.S("ratobo_sem_capacete");
        Som.Tocar("carimbo", 1.6f);
        Efeitos.Texto(transform.position + Vector3.up * 1.4f, "Plonk!", Color.white, 36f, 0.7f);
    }

    public override void Reiniciar()
    {
        base.Reiniciar();
        comCapacete = true;
        sr.sprite = Arte.S("ratobo");
    }
}
