using UnityEngine;

/// <summary>
/// Grudinho (slime): anda de um lado para o outro entre as bordas da plataforma.
/// Derrota: pisar, soco ou chute. Vida 1 (roteiro 7.1).
/// </summary>
public class InimigoSlime : Inimigo
{
    public float velocidade = 1.3f;

    protected override void Awake()
    {
        base.Awake();
        desenhoOlhaDireita = true;
    }

    protected override void Comportamento()
    {
        Respirar(0.06f);
        if (Time.time >= atordoadoAte) Patrulhar(velocidade);
    }
}
