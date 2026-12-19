using System.Collections;
using UnityEngine;

/// <summary>Base dos chefes: barra de vida no HUD, acerto por pisão/golpe, dano por contato, reinício da fase atual da luta.</summary>
public abstract class Chefe : MonoBehaviour
{
    public static Chefe Atual;

    public string nome = "Chefe";
    public int Vida { get; protected set; }
    public int VidaMaxima { get; protected set; }
    public bool Lutando { get; protected set; }
    [Tooltip("Roteiro que roda quando o chefe é vencido (conversa, fita, fim do jogo...).")]
    public Roteiro aoVencer;

    protected KatController kat;
    protected SpriteRenderer sr;
    protected Transform visual;
    protected Vector2 tamanho = new Vector2(1.2f, 1.8f);
    protected float invulneravelAte;
    int ultimoGolpe = -1;

    public Rect Area => new Rect(transform.position.x - tamanho.x * 0.5f, transform.position.y, tamanho.x, tamanho.y);

    /// <summary>Usa o filho "Visual" do prefab; se não houver, cria um.</summary>
    protected void CriarVisual(string sprite, float altura, int ordem = 12)
    {
        var existente = transform.Find("Visual");
        if (existente != null && existente.TryGetComponent(out sr))
        {
            visual = existente;
            return;
        }
        var go = new GameObject("Visual");
        go.transform.SetParent(transform, false);
        sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Arte.S(sprite);
        sr.sortingOrder = ordem;
        float h = sr.sprite.bounds.size.y;
        go.transform.localScale = Vector3.one * (altura / Mathf.Max(0.01f, h));
        visual = go.transform;
    }

    protected virtual void OnEnable() { Atual = this; }
    protected virtual void OnDisable() { if (Atual == this) Atual = null; }

    public abstract void Comecar();
    /// <summary>A Kat tirou soneca: volta ao começo da etapa atual da luta.</summary>
    public abstract void Reiniciar();

    protected KatController Kat
    {
        get
        {
            if (kat == null) kat = FindAnyObjectByType<KatController>();
            return kat;
        }
    }

    /// <summary>A Kat acertou este retângulo neste quadro (pisão e/ou golpe)?</summary>
    protected bool KatAcertou(Rect area, bool pisao, bool golpe)
    {
        var k = Kat;
        if (k == null || k.Morta || Time.time < invulneravelAte) return false;
        if (golpe && k.GolpeAtivo && k.GolpeId != ultimoGolpe && k.AreaGolpe.Overlaps(area))
        {
            ultimoGolpe = k.GolpeId;
            if (k.TipoGolpe == KatController.Golpe.Chute) k.QuicarDoChute();
            return true;
        }
        if (pisao && k.Vel.y < 0f && k.Area.Overlaps(area) && k.Pos.y > area.yMin + area.height * 0.45f)
        {
            k.Quicar();
            return true;
        }
        return false;
    }

    protected void DanoContato(Rect area)
    {
        var k = Kat;
        if (k == null || k.Morta) return;
        if (k.Area.Overlaps(area)) k.ReceberDano(1, area.center.x);
    }

    protected void Machucar()
    {
        Vida = Mathf.Max(0, Vida - 1);
        invulneravelAte = Time.time + 0.8f;
        Som.Tocar("forte", 0.8f);
        CameraKat.Tremer(0.15f, 0.2f);
        Efeitos.Estrelinhas(Area.center, 8, 5f);
        StartCoroutine(PiscarVermelho());
    }

    IEnumerator PiscarVermelho()
    {
        for (int i = 0; i < 4; i++)
        {
            if (sr != null) sr.color = new Color(1f, 0.5f, 0.55f);
            yield return new WaitForSeconds(0.08f);
            if (sr != null) sr.color = Color.white;
            yield return new WaitForSeconds(0.08f);
        }
    }

    protected IEnumerator Saltar(Vector3 de, Vector3 para, float duracao, float altura)
    {
        float t = 0f;
        while (t < duracao)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duracao);
            transform.position = Vector3.Lerp(de, para, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * altura;
            yield return null;
        }
        transform.position = para;
    }

    protected void Virar(float dir, bool desenhoOlhaDireita)
    {
        if (sr != null && dir != 0f) sr.flipX = desenhoOlhaDireita ? dir < 0f : dir > 0f;
    }

    /// <summary>Marca vermelha/escura no chão que avisa onde o ataque vai cair.</summary>
    protected SpriteRenderer Aviso(Rect r, Color cor)
    {
        var go = new GameObject("Aviso");
        go.transform.SetParent(transform.parent, false);
        go.transform.position = r.center;
        var s = go.AddComponent<SpriteRenderer>();
        s.sprite = Arte.S("ui_branco");
        s.color = cor;
        s.sortingOrder = 3;
        var b = s.sprite.bounds.size;
        go.transform.localScale = new Vector3(r.width / b.x, r.height / b.y, 1f);
        return s;
    }
}
