using UnityEngine;

/// <summary>
/// Região que dispara o <see cref="Roteiro"/> do mesmo objeto quando a Kat entra (dicas, conversas, eventos).
/// A área começa na posição do objeto (centro embaixo) e aparece como um retângulo amarelo na Scene.
/// </summary>
[RequireComponent(typeof(Roteiro))]
public class Gatilho : MonoBehaviour
{
    [Tooltip("Largura e altura da área. A posição do objeto é o centro da borda de baixo.")]
    public Vector2 tamanho = new Vector2(1f, 300f);
    public bool repetir;

    Roteiro roteiro;
    KatController kat;
    bool disparado;

    public Rect Area => new Rect(transform.position.x - tamanho.x * 0.5f, transform.position.y, tamanho.x, tamanho.y);

    void Awake() { roteiro = GetComponent<Roteiro>(); }

    void Update()
    {
        if (disparado && !repetir) return;
        if (kat == null) { kat = GerenteFase.I != null ? GerenteFase.I.kat : FindAnyObjectByType<KatController>(); if (kat == null) return; }
        if (kat.Morta || !GerenteFase.PodeControlar) return;
        bool dentro = Area.Overlaps(kat.Area);
        if (dentro && !disparado)
        {
            disparado = true;
            roteiro.Executar();
        }
        else if (!dentro && repetir) disparado = false;
    }

    void OnDrawGizmos()
    {
        var a = Area;
        float alt = Mathf.Min(a.height, 12f);
        Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.8f);
        Gizmos.DrawWireCube(new Vector3(a.center.x, a.yMin + alt * 0.5f, 0f), new Vector3(a.width, alt, 0f));
    }
}
