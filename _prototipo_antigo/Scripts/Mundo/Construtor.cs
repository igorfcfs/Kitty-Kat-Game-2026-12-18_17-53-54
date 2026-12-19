using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Monta uma fase por código (chão, plataformas, itens, inimigos, NPCs, gatilhos de diálogo).
/// Medidas em unidades do mundo: a Kat tem ~1,65 de altura, pula ~3,5 para cima e ~4,5 para o lado.
/// Convenção: x0/x1 = bordas esquerda/direita, y = topo da plataforma (onde ficam os pés).
/// </summary>
public class Construtor
{
    public static Construtor Atual;

    public readonly Transform raiz;
    public string chaoSprite = "chao_campos";
    public string fundo = "fundo_campos";
    public Vector3 inicioKat = new Vector3(2f, 0f, 0f);
    public Rect limites = new Rect(-2f, -6f, 200f, 30f);
    public float alturaMorte = -8f;
    public bool vertical;
    public readonly List<Action<KatController>> aoCriarKat = new List<Action<KatController>>();
    public Action aoComecar;
    public int estrelasNaFase;

    public Construtor(Transform raiz)
    {
        this.raiz = raiz;
        Atual = this;
        Efeitos.Raiz = raiz;
    }

    // ------------------------------------------------------------------ helpers de sprite

    public GameObject Objeto(string nome, Vector3 pos)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(raiz, false);
        go.transform.position = pos;
        return go;
    }

    /// <summary>Cria um sprite com uma altura (em unidades) definida.</summary>
    public SpriteRenderer Sprite(string nome, string sprite, Vector3 pos, float altura, int ordem)
    {
        var go = Objeto(nome, pos);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Arte.S(sprite);
        sr.sortingOrder = ordem;
        float h = sr.sprite.bounds.size.y;
        if (h > 0f) go.transform.localScale = Vector3.one * (altura / h);
        return sr;
    }

    // ------------------------------------------------------------------ chão e plataformas

    public Solido Bloco(float x0, float x1, float yTopo, float yBase, string sprite = null, Solido.Tipo tipo = Solido.Tipo.Solido)
    {
        var go = Objeto("Bloco", new Vector3((x0 + x1) * 0.5f, (yTopo + yBase) * 0.5f, 0f));
        var vis = new GameObject("Visual");
        vis.transform.SetParent(go.transform, false);
        var sr = vis.AddComponent<SpriteRenderer>();
        sr.sprite = Arte.S(sprite ?? chaoSprite);
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = new Vector2(x1 - x0, yTopo - yBase);
        sr.sortingOrder = tipo == Solido.Tipo.MaoUnica ? 2 : 1;
        var s = go.AddComponent<Solido>();
        s.tipo = tipo;
        s.tamanho = new Vector2(x1 - x0, yTopo - yBase);
        return s;
    }

    /// <summary>Chão sólido que vai até o fundo da tela.</summary>
    public Solido Chao(float x0, float x1, float y = 0f) => Bloco(x0, x1, y, alturaMorte - 4f);

    /// <summary>Plataforma flutuante sólida.</summary>
    public Solido Plat(float x0, float y, float largura, float espessura = 0.7f, string sprite = null) =>
        Bloco(x0, x0 + largura, y, y - espessura, sprite);

    /// <summary>Plataforma de mão única (passa por baixo, pisa por cima; ▼ + pular desce).</summary>
    public Solido Mao(float x0, float y, float largura, string sprite = "galho") =>
        Bloco(x0, x0 + largura, y, y - 0.45f, sprite, Solido.Tipo.MaoUnica);

    public Solido Movel(Solido s, Vector2 deslocamento, float periodo)
    {
        s.deslocamento = deslocamento;
        s.periodo = periodo;
        return s;
    }

    public Solido Cai(Solido s) { s.cai = true; return s; }
    public Solido Mola(Solido s, float forca = 1.22f) { s.mola = forca; return s; }
    public Solido Esteira(Solido s, float vel) { s.esteira = vel; return s; }
    public Solido Elevador(Solido s, float alturaMax) { s.elevador = true; s.alturaElevador = alturaMax; return s; }

    /// <summary>Cogumelo-mola: pulo alto.</summary>
    public Solido Cogumelo(float x, float y)
    {
        var s = Bloco(x - 0.6f, x + 0.6f, y + 0.9f, y, "chao_bosque");
        s.GetComponentInChildren<SpriteRenderer>().enabled = false;
        Sprite("Cogumelo", "cogumelo", new Vector3(x, y + 0.45f, 0f), 1.1f, 3).transform.SetParent(s.transform, true);
        return Mola(s, 1.35f);
    }

    /// <summary>Novelo-bloco / pilha de pastas: quebra com soco (ou só chute).</summary>
    public Quebravel Quebra(float x, float yBase, string sprite = "novelo_bloco", bool soChute = false, Coletavel.Tipo? solta = null)
    {
        var s = Bloco(x - 0.5f, x + 0.5f, yBase + 1f, yBase, "chao_bosque");
        var vis = s.GetComponentInChildren<SpriteRenderer>();
        vis.drawMode = SpriteDrawMode.Simple;
        vis.sprite = Arte.S(sprite);
        vis.transform.localScale = Vector3.one * (1f / vis.sprite.bounds.size.y);
        vis.sortingOrder = 3;
        var q = s.gameObject.AddComponent<Quebravel>();
        q.soChute = soChute;
        q.solta = solta;
        return q;
    }

    // ------------------------------------------------------------------ itens

    public Coletavel Item(Coletavel.Tipo tipo, float x, float y, bool flutua = true)
    {
        string sp = tipo == Coletavel.Tipo.Estrela ? "estrela" : tipo == Coletavel.Tipo.Coracao ? "coracao" :
                    tipo == Coletavel.Tipo.Laco ? "laco" : tipo == Coletavel.Tipo.Fita ? "fita" : "carimbo";
        float h = tipo == Coletavel.Tipo.Fita ? 2.2f : tipo == Coletavel.Tipo.Laco ? 0.8f : tipo == Coletavel.Tipo.Carimbo ? 0.7f : 0.6f;
        var sr = Sprite(tipo.ToString(), sp, new Vector3(x, y, 0f), h, 6);
        var c = sr.gameObject.AddComponent<Coletavel>();
        c.tipo = tipo;
        c.flutua = flutua;
        if (tipo == Coletavel.Tipo.Fita) c.raio = 0.9f;
        if (tipo == Coletavel.Tipo.Estrela) estrelasNaFase++;
        return c;
    }

    public void Estrela(float x, float y) => Item(Coletavel.Tipo.Estrela, x, y);

    public void Estrelas(float x0, float y, int n, float dx = 1f)
    {
        for (int i = 0; i < n; i++) Estrela(x0 + i * dx, y);
    }

    /// <summary>Estrelas no arco de um pulo (ensina o pulo, roteiro 6.1).</summary>
    public void Arco(float x0, float y, float largura, float altura, int n)
    {
        for (int i = 0; i < n; i++)
        {
            float k = n == 1 ? 0.5f : i / (float)(n - 1);
            Estrela(x0 + largura * k, y + 4f * altura * k * (1f - k));
        }
    }

    public void Coracao(float x, float y) => Item(Coletavel.Tipo.Coracao, x, y);

    public void Laco(int indice, float x, float y)
    {
        if ((Progresso.Lacos(Jogo.FaseAtual) & (1 << indice)) != 0)
        {
            // já pego: aparece transparente e não conta de novo
            var sr = Sprite("Laço (pego)", "laco", new Vector3(x, y, 0f), 0.8f, 6);
            sr.color = new Color(1f, 1f, 1f, 0.3f);
            return;
        }
        var c = Item(Coletavel.Tipo.Laco, x, y);
        c.indiceLaco = indice;
    }

    public void Fita(float x, float y) => Item(Coletavel.Tipo.Fita, x, y + 1.1f, false);

    // ------------------------------------------------------------------ inimigos

    public T Inimigo<T>(string sprite, float x, float y, float altura, float esq, float dir, int ordem = 8) where T : Inimigo
    {
        var sr = Sprite(typeof(T).Name, sprite, new Vector3(x, y, 0f), altura, ordem);
        var b = sr.sprite.bounds.size;
        float largura = altura * b.x / Mathf.Max(0.01f, b.y);
        var ini = sr.gameObject.AddComponent<T>();
        ini.tamanho = new Vector2(largura * 0.7f, altura * 0.8f);
        ini.esquerda = esq;
        ini.direita = dir;
        return ini;
    }

    public InimigoSlime Grudinho(float x, float y, float esq, float dir, bool cola = false) =>
        Inimigo<InimigoSlime>(cola ? "grudinho_cola" : "grudinho", x, y, 0.85f, esq, dir);

    public Ratobo Ratobo(float x, float y, float esq, float dir) => Inimigo<Ratobo>("ratobo", x, y, 1.0f, esq, dir);

    public CorvoClipe Corvo(float x, float y) => Inimigo<CorvoClipe>("corvo", x, y, 0.9f, x - 20f, x + 20f);

    public PomboCarimbo Pombo(float x, float y, float esq, float dir) => Inimigo<PomboCarimbo>("pombo", x, y, 0.95f, esq, dir);

    public CaoGravata Cao(float x, float y, float esq, float dir) => Inimigo<CaoGravata>("cao", x, y, 1.6f, esq, dir);

    public NinjaShuriken NinjaShuriken(float x, float y) => Inimigo<NinjaShuriken>("ninja_vermelho", x, y, 1.3f, x - 1f, x + 1f);

    public NinjaKunai NinjaKunai(float x, float y, float esq, float dir) => Inimigo<NinjaKunai>("ninja_azul", x, y, 1.3f, esq, dir);

    public NinjaSombra NinjaSombra(float x, float y, Vector3 outro)
    {
        var n = Inimigo<NinjaSombra>("ninja_roxo", x, y, 1.3f, x - 1f, x + 1f);
        n.outroTelhado = outro;
        return n;
    }

    // ------------------------------------------------------------------ cenário e NPCs

    public SpriteRenderer Deco(string sprite, float x, float y, float altura, float parallax = 0f, int ordem = -10, Color? cor = null)
    {
        var sr = Sprite("Deco " + sprite, sprite, new Vector3(x, y, 0f), altura, ordem);
        if (cor.HasValue) sr.color = cor.Value;
        if (parallax > 0f)
        {
            var p = sr.gameObject.AddComponent<Parallax>();
            p.fator = parallax;
        }
        return sr;
    }

    public Figurante Npc(string sprite, float x, float y, float altura = 1.4f, bool estatua = false, bool espelhar = false)
    {
        var sr = Sprite("NPC " + sprite, sprite, new Vector3(x, y, 0f), altura, 7);
        sr.flipX = espelhar;
        var f = sr.gameObject.AddComponent<Figurante>();
        f.estatua = estatua;
        return f;
    }

    public Checkpoint Checkpoint(float x, float y, Figurante estatua = null, string frase = "Muito bem, Kat!")
    {
        var sr = Sprite("Checkpoint", "checkpoint", new Vector3(x, y, 0f), 2.4f, 4);
        var c = sr.gameObject.AddComponent<Checkpoint>();
        c.estatua = estatua;
        c.frase = frase;
        return c;
    }

    public Gatilho Gatilho(float x0, float x1, Action acao, float y0 = -100f, float y1 = 200f)
    {
        var go = Objeto("Gatilho", new Vector3(x0, y0, 0f));
        var g = go.AddComponent<Gatilho>();
        g.area = Rect.MinMaxRect(x0, y0, x1, y1);
        g.acao = acao;
        return g;
    }

    public void Dica(float x, string texto, string quem = "Vovó Bigodinha") =>
        Gatilho(x - 0.5f, x + 0.5f, () => Dialogo.Dica(quem, texto));

    public void Conversa(float x, Action fim, params Fala[] falas) =>
        Gatilho(x - 0.5f, x + 0.5f, () => Dialogo.Mostrar(fim, falas));

    public static Fala F(string quem, string texto, string expr = "") => new Fala(quem, texto, expr);
}
