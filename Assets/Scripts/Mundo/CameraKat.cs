using UnityEngine;

/// <summary>
/// Câmera (roteiro 8.10): segue a Kat com folga (dead zone), olha um pouco à frente, respeita os
/// limites da fase, treme de leve (pode desligar nas opções). Em fase vertical não desce além do
/// último andar alcançado. O fundo da fase é um filho da câmera.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraKat : MonoBehaviour
{
    public static CameraKat I { get; private set; }

    public Transform alvo;
    public float tamanho = 5.5f;
    public Vector2 folga = new Vector2(1.2f, 1.5f);
    public float olharAFrente = 2.2f;
    public Rect limites = new Rect(-1000, -1000, 2000, 2000);
    public bool vertical;
    public bool fixa;
    public Vector3 posFixa;
    [Tooltip("Fundo da fase (filho da câmera, acompanha a tela).")]
    public SpriteRenderer fundo;

    Camera cam;
    Vector3 foco;
    float frente;
    float tremerAte, forcaTremor;
    float maiorY = float.NegativeInfinity;
    bool pularLerp;

    void Awake()
    {
        I = this;
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = tamanho;
    }

    public static void Tremer(float duracao, float forca)
    {
        if (I == null || !Progresso.TremorDeTela) return;
        I.tremerAte = Time.unscaledTime + duracao;
        I.forcaTremor = forca;
    }

    public void Configurar(Transform novoAlvo, Rect novosLimites, bool ehVertical)
    {
        alvo = novoAlvo;
        limites = novosLimites;
        vertical = ehVertical;
        fixa = false;
        maiorY = float.NegativeInfinity;
        cam.orthographicSize = tamanho;
        if (alvo != null)
        {
            foco = alvo.position + Vector3.up * 2.5f;
            frente = 0f;
        }
        AjustarFundo();
        pularLerp = true;
        LateUpdate();
    }

    public void Fixar(Vector3 pos)
    {
        fixa = true;
        posFixa = pos;
    }

    /// <summary>Estica o fundo (filho da câmera) para cobrir a tela inteira, com folga.</summary>
    public void AjustarFundo()
    {
        if (fundo == null || fundo.sprite == null) return;
        var b = fundo.sprite.bounds.size;
        float altura = tamanho * 2f * 1.05f;
        float largura = altura * Mathf.Max(cam != null ? cam.aspect : 16f / 9f, 16f / 9f);
        float esc = Mathf.Max(altura / b.y, largura / b.x);
        fundo.transform.localScale = new Vector3(esc, esc, 1f);
    }

    void LateUpdate()
    {
        Vector3 pos;
        if (fixa)
        {
            pos = posFixa;
        }
        else if (alvo != null)
        {
            var a = alvo.position + Vector3.up * 2f;
            if (a.x > foco.x + folga.x) foco.x = a.x - folga.x;
            if (a.x < foco.x - folga.x) foco.x = a.x + folga.x;
            if (a.y > foco.y + folga.y) foco.y = a.y - folga.y;
            if (a.y < foco.y - folga.y) foco.y = a.y + folga.y;

            var k = alvo.GetComponent<KatController>();
            if (k != null && Mathf.Abs(k.Vel.x) > 0.5f)
                frente = Mathf.MoveTowards(frente, (k.OlhandoDireita ? 1f : -1f) * olharAFrente, Time.deltaTime * 4f);

            pos = new Vector3(foco.x + frente, foco.y, -10f);
            if (vertical)
            {
                maiorY = Mathf.Max(maiorY, pos.y);
                pos.y = Mathf.Max(pos.y, maiorY - 3f);
            }
            float meiaAlt = cam.orthographicSize;
            float meiaLarg = meiaAlt * cam.aspect;
            pos.x = limites.width > meiaLarg * 2f ? Mathf.Clamp(pos.x, limites.xMin + meiaLarg, limites.xMax - meiaLarg) : limites.center.x;
            pos.y = limites.height > meiaAlt * 2f ? Mathf.Clamp(pos.y, limites.yMin + meiaAlt, limites.yMax - meiaAlt) : limites.center.y;
            if (!pularLerp) pos = Vector3.Lerp(transform.position, pos, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
            pularLerp = false;
            pos.z = -10f;
        }
        else
        {
            pos = transform.position;
        }

        if (Time.unscaledTime < tremerAte)
            pos += (Vector3)Random.insideUnitCircle * forcaTremor;
        transform.position = pos;
    }
}
