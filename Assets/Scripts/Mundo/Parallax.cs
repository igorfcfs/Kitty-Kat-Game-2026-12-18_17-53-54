using UnityEngine;

/// <summary>Camadas de fundo que andam mais devagar que a câmera (parallax).</summary>
[DefaultExecutionOrder(100)] // depois da câmera, para o fundo não tremer
public class Parallax : MonoBehaviour
{
    [Tooltip("0 = anda com o mundo; 1 = parado na tela (bem longe).")]
    [Range(0f, 1f)] public float fator = 0.5f;
    [Tooltip("Usa o mesmo fator na vertical.")]
    public bool fatorVertical;
    [Tooltip("Quanto acompanha a câmera na vertical (ignorado se Fator Vertical estiver ligado).")]
    [Range(0f, 1f)] public float fatorY;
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
        p.y += cam.position.y * (fatorVertical ? fator : fatorY);
        transform.position = p;
    }
}
