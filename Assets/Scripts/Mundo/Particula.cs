using UnityEngine;

/// <summary>Partícula simples (sprite que voa, gira e some).</summary>
public class Particula : MonoBehaviour
{
    public Vector2 vel;
    public float vida = 0.5f, gravidade, giro;
    float t;
    SpriteRenderer sr;
    Vector3 escala;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        escala = transform.localScale;
    }

    void Update()
    {
        t += Time.deltaTime;
        vel.y += gravidade * Time.deltaTime;
        transform.position += (Vector3)(vel * Time.deltaTime);
        transform.Rotate(0f, 0f, giro * Time.deltaTime);
        float k = t / vida;
        transform.localScale = escala * (1f + 0.3f * k);
        if (sr != null) sr.color = new Color(1f, 1f, 1f, 1f - k);
        if (t >= vida) Destroy(gameObject);
    }
}
