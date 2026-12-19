using UnityEngine;

/// <summary>NPC (gatinho de Catland, Pipoca...). Pode começar cinza como estátua e ganhar cor.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Figurante : MonoBehaviour
{
    public bool estatua;
    public bool pulinho = true;
    SpriteRenderer sr;
    Vector3 escala;
    float corEm = -10f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        escala = transform.localScale;
    }

    void Start()
    {
        if (estatua) sr.color = new Color(0.62f, 0.62f, 0.66f);
    }

    public void Colorir()
    {
        estatua = false;
        corEm = Time.time;
        Som.Tocar("harpa");
        Efeitos.Texto(transform.position + Vector3.up * 1.8f, "Prrr...", Arte.Rosa, 40f, 1.2f);
    }

    void Update()
    {
        if (!estatua)
        {
            float k = Mathf.Clamp01((Time.time - corEm) / 0.8f);
            sr.color = Color.Lerp(new Color(0.62f, 0.62f, 0.66f), Color.white, k);
            if (pulinho)
            {
                float s = Mathf.Sin(Time.time * 6f) * 0.04f;
                transform.localScale = new Vector3(escala.x * (1f + s), escala.y * (1f - s), 1f);
            }
        }
    }
}
