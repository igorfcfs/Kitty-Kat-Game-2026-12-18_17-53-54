using UnityEngine;

/// <summary>
/// Novelo-bloco (soco ou chute) e pilha de pastas (só chute). Às vezes solta estrela ou coração.
/// Fica junto de um <see cref="Solido"/> no mesmo objeto.
/// </summary>
[RequireComponent(typeof(Solido))]
public class Quebravel : MonoBehaviour
{
    public bool soChute;
    [Tooltip("Item escondido (desativado na cena) que aparece quando o bloco quebra. Opcional.")]
    public GameObject itemEscondido;
    Solido solido;
    KatController kat;
    int ultimoGolpe = -1;
    bool quebrado;

    void Awake() { solido = GetComponent<Solido>(); }

    void Update()
    {
        if (quebrado) return;
        if (kat == null) { kat = FindAnyObjectByType<KatController>(); if (kat == null) return; }
        if (!kat.GolpeAtivo || kat.GolpeId == ultimoGolpe) return;
        var golpe = kat.AreaGolpe;
        golpe.xMin -= 0.15f; golpe.xMax += 0.15f;
        if (!golpe.Overlaps(solido.Area)) return;
        ultimoGolpe = kat.GolpeId;
        if (soChute && kat.TipoGolpe != KatController.Golpe.Chute)
        {
            Efeitos.Texto(transform.position + Vector3.up, "Chute!", Color.white, 36f, 0.7f);
            Som.Tocar("tsc", 0.7f);
            return;
        }
        Quebrar();
    }

    void Quebrar()
    {
        quebrado = true;
        solido.Desativar();
        Som.Tocar("quebra");
        Efeitos.Fumaca(transform.position, 0.8f);
        Efeitos.Estrelinhas(transform.position, 5);
        CameraKat.Tremer(0.08f, 0.1f);
        if (itemEscondido != null) itemEscondido.SetActive(true);
    }
}
