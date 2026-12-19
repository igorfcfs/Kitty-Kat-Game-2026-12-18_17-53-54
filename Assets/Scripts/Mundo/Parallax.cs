using UnityEngine;

/// <summary>Camadas de fundo que andam mais devagar que a câmera (parallax).</summary>
public class Parallax : MonoBehaviour
{
    [Range(0f, 1f)] public float fator = 0.5f;
    public bool fatorVertical;
    Vector3 basePos;
    Transform cam;

    void Start()
    {
        basePos = transform.position;
        if (Camera.main != null) cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (cam == null) return;
        var p = basePos;
        p.x += cam.position.x * fator;
        if (fatorVertical) p.y += cam.position.y * fator;
        transform.position = p;
    }
}
