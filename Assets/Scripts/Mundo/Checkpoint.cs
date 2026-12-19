using UnityEngine;

/// <summary>
/// Arranhador com bandeira de laço (roteiro 8.9): ao tocar, a bandeira sobe, o gatinho-estátua perto
/// volta a ter cor e a Vovó diz uma frase curta. A soneca volta para cá.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Checkpoint : MonoBehaviour
{
    public Figurante estatua;
    public string frase = "Muito bem, Kat!";
    public bool ativo;
    KatController kat;
    SpriteRenderer sr;

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    void Update()
    {
        if (ativo) return;
        if (kat == null) { kat = FindAnyObjectByType<KatController>(); if (kat == null) return; }
        if (kat.Morta) return;
        if (Mathf.Abs(kat.Pos.x - transform.position.x) < 0.8f && Mathf.Abs(kat.Pos.y - transform.position.y) < 2.5f)
            Ativar();
    }

    void Ativar()
    {
        ativo = true;
        sr.sprite = Arte.S("checkpoint_on");
        Som.Tocar("sino");
        Efeitos.Coracoes(transform.position + Vector3.up * 2f, 6);
        if (estatua != null) estatua.Colorir();
        GerenteFase.I?.SalvarCheckpoint(new Vector3(transform.position.x, transform.position.y, 0f));
        Dialogo.Dica("Vovó", frase);
    }
}
