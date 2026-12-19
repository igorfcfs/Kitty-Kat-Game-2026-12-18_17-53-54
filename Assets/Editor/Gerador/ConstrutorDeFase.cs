using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Usado só pelo gerador (no editor) para montar cada cena de fase uma vez, com instâncias dos prefabs.
/// Medidas em unidades do mundo: a Kat tem ~1,65 de altura, pula ~3,5 para cima e ~4,5 para o lado.
/// Convenção: x0/x1 = bordas esquerda/direita, y = topo da plataforma (onde ficam os pés).
/// </summary>
public class ConstrutorDeFase
{
    public string chaoSprite = "chao_campos";
    public string fundo = "fundo_campos";
    public Vector3 inicioKat = new Vector3(2f, 0f, 0f);
    public Rect limites = new Rect(-2f, -6f, 200f, 30f);
    public float alturaMorte = -8f;
    public bool vertical;
    public string textoNoPrimeiroPisao = "";
    public Roteiro aoComecar;

    public const string GChao = "Cenario/Chao e Plataformas", GDeco = "Cenario/Decoracao", GCheck = "Cenario/Checkpoints",
        GItens = "Itens", GInimigos = "Inimigos", GNpcs = "Personagens", GChefe = "Chefe", GEventos = "Eventos";

    readonly Dictionary<string, Transform> grupos = new Dictionary<string, Transform>();

    public Transform Grupo(string caminho)
    {
        if (grupos.TryGetValue(caminho, out var t) && t != null) return t;
        Transform pai = null;
        int i = caminho.LastIndexOf('/');
        if (i >= 0) pai = Grupo(caminho.Substring(0, i));
        var go = new GameObject(i >= 0 ? caminho.Substring(i + 1) : caminho);
        if (pai != null) go.transform.SetParent(pai, false);
        grupos[caminho] = go.transform;
        return go.transform;
    }

    public GameObject Instanciar(string prefab, Vector3 pos, string grupo, string nome = null)
    {
        var p = GeradorPrefabs.Carregar(prefab);
        if (p == null) { Debug.LogError("[Gerador] Prefab não encontrado: " + prefab); return new GameObject(prefab); }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(p);
        go.transform.SetParent(Grupo(grupo), false);
        go.transform.position = pos;
        if (nome != null) go.name = nome;
        return go;
    }

    public GameObject Objeto(string nome, Vector3 pos, string grupo)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(Grupo(grupo), false);
        go.transform.position = pos;
        return go;
    }

    public SpriteRenderer Sprite(string nome, string sprite, Vector3 pos, float altura, int ordem, string grupo)
    {
        var sr = GeradorPrefabs.SpriteObj(nome, sprite, altura, ordem, Grupo(grupo));
        sr.transform.position = pos;
        return sr;
    }

    // ------------------------------------------------------------------ chão e plataformas

    public Solido Bloco(float x0, float x1, float yTopo, float yBase, string sprite = null, Solido.Tipo tipo = Solido.Tipo.Solido)
    {
        var tam = new Vector2(x1 - x0, yTopo - yBase);
        string sp = sprite ?? chaoSprite;
        var go = Instanciar(tipo == Solido.Tipo.MaoUnica ? "Cenario/PlataformaMaoUnica" : "Cenario/Bloco",
            new Vector3((x0 + x1) * 0.5f, (yTopo + yBase) * 0.5f, 0f), GChao,
            (tipo == Solido.Tipo.MaoUnica ? "Plataforma (" : "Bloco (") + sp + ")");
        var s = go.GetComponent<Solido>();
        s.tipo = tipo;
        s.tamanho = tam;
        var sr = go.transform.Find("Visual").GetComponent<SpriteRenderer>();
        sr.sprite = UIK.S(sp);
        sr.size = tam;
        sr.sortingOrder = tipo == Solido.Tipo.MaoUnica ? 2 : 1;
        return s;
    }

    /// <summary>Chão sólido que vai até o fundo da tela.</summary>
    public Solido Chao(float x0, float x1, float y = 0f) => Renomear(Bloco(x0, x1, y, alturaMorte - 4f), "Chao");

    /// <summary>Plataforma flutuante sólida.</summary>
    public Solido Plat(float x0, float y, float largura, float espessura = 0.7f, string sprite = null) =>
        Renomear(Bloco(x0, x0 + largura, y, y - espessura, sprite), "Plataforma flutuante (" + (sprite ?? chaoSprite) + ")");

    /// <summary>Plataforma de mão única (passa por baixo, pisa por cima; ▼ + pular desce).</summary>
    public Solido Mao(float x0, float y, float largura, string sprite = "galho") =>
        Bloco(x0, x0 + largura, y, y - 0.45f, sprite, Solido.Tipo.MaoUnica);

    static Solido Renomear(Solido s, string nome) { s.name = nome; return s; }

    public Solido Movel(Solido s, Vector2 deslocamento, float periodo)
    {
        s.deslocamento = deslocamento;
        s.periodo = periodo;
        s.name += " [móvel]";
        return s;
    }

    public Solido Cai(Solido s) { s.cai = true; s.name += " [cai]"; return s; }
    public Solido Mola(Solido s, float forca = 1.22f) { s.mola = forca; s.name += " [mola]"; return s; }
    public Solido Esteira(Solido s, float vel) { s.esteira = vel; s.name = "Esteira"; return s; }
    public Solido Elevador(Solido s, float alturaMax) { s.elevador = true; s.alturaElevador = alturaMax; s.name = "Elevador"; return s; }

    /// <summary>Cogumelo-mola: pulo alto.</summary>
    public Solido Cogumelo(float x, float y) => Instanciar("Cenario/Cogumelo", new Vector3(x, y + 0.45f, 0f), GChao).GetComponent<Solido>();

    /// <summary>Novelo-bloco / pilha de pastas: quebra com soco (ou só chute). Pode esconder um item.</summary>
    public Quebravel Quebra(float x, float yBase, string sprite = "novelo_bloco", bool soChute = false, Coletavel.Tipo? solta = null)
    {
        var go = Instanciar(sprite == "pastas" ? "Cenario/PilhaDePastas" : "Cenario/NoveloBloco", new Vector3(x, yBase + 0.5f, 0f), GChao);
        var q = go.GetComponent<Quebravel>();
        q.soChute = soChute;
        if (solta.HasValue)
        {
            var item = Item(solta.Value, x, yBase + 0.2f, false);
            item.name += " (escondido no bloco)";
            item.gameObject.SetActive(false);
            q.itemEscondido = item.gameObject;
        }
        return q;
    }

    // ------------------------------------------------------------------ itens

    public Coletavel Item(Coletavel.Tipo tipo, float x, float y, bool flutua = true)
    {
        string prefab = tipo == Coletavel.Tipo.Estrela ? "Estrela" : tipo == Coletavel.Tipo.Coracao ? "Coracao" :
                        tipo == Coletavel.Tipo.Laco ? "LacoDourado" : tipo == Coletavel.Tipo.Fita ? "FitaDoNovelo" : "Carimbo";
        var c = Instanciar("Itens/" + prefab, new Vector3(x, y, 0f), GItens).GetComponent<Coletavel>();
        c.flutua = flutua;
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
        var c = Item(Coletavel.Tipo.Laco, x, y);
        c.indiceLaco = indice;
        c.name = "LacoDourado " + (indice + 1);
    }

    public Coletavel Fita(float x, float y) => Item(Coletavel.Tipo.Fita, x, y + 1.1f, false);

    // ------------------------------------------------------------------ inimigos

    public T Inimigo<T>(string prefab, float x, float y, float esq, float dir) where T : Inimigo
    {
        var ini = Instanciar("Inimigos/" + prefab, new Vector3(x, y, 0f), GInimigos).GetComponent<T>();
        ini.esquerda = esq;
        ini.direita = dir;
        return ini;
    }

    public InimigoSlime Grudinho(float x, float y, float esq, float dir, bool cola = false) =>
        Inimigo<InimigoSlime>(cola ? "GrudinhoCola" : "Grudinho", x, y, esq, dir);
    public Ratobo Ratobo(float x, float y, float esq, float dir) => Inimigo<Ratobo>("Ratobo", x, y, esq, dir);
    public CorvoClipe Corvo(float x, float y) => Inimigo<CorvoClipe>("CorvoClipe", x, y, x - 20f, x + 20f);
    public PomboCarimbo Pombo(float x, float y, float esq, float dir) => Inimigo<PomboCarimbo>("PomboCarimbo", x, y, esq, dir);
    public CaoGravata Cao(float x, float y, float esq, float dir) => Inimigo<CaoGravata>("CaoGravata", x, y, esq, dir);
    public NinjaShuriken NinjaShuriken(float x, float y) => Inimigo<NinjaShuriken>("NinjaShuriken", x, y, x - 1f, x + 1f);
    public NinjaKunai NinjaKunai(float x, float y, float esq, float dir) => Inimigo<NinjaKunai>("NinjaKunai", x, y, esq, dir);

    public NinjaSombra NinjaSombra(float x, float y, Vector3 outro)
    {
        var n = Inimigo<NinjaSombra>("NinjaSombra", x, y, x - 1f, x + 1f);
        n.outroTelhado = outro;
        return n;
    }

    // ------------------------------------------------------------------ cenário e NPCs

    public SpriteRenderer Deco(string sprite, float x, float y, float altura, float parallax = 0f, int ordem = -10, Color? cor = null)
    {
        var sr = Sprite(sprite, sprite, new Vector3(x, y, 0f), altura, ordem, GDeco);
        if (cor.HasValue) sr.color = cor.Value;
        if (parallax > 0f) sr.gameObject.AddComponent<Parallax>().fator = parallax;
        return sr;
    }

    public Figurante Npc(string prefab, float x, float y, bool espelhar = false)
    {
        var go = Instanciar("Personagens/NPCs/" + prefab, new Vector3(x, y, 0f), GNpcs);
        go.GetComponent<SpriteRenderer>().flipX = espelhar;
        return go.GetComponent<Figurante>();
    }

    public Checkpoint Checkpoint(float x, float y, Figurante estatua = null, string frase = "Muito bem, Kat!")
    {
        var c = Instanciar("Cenario/Checkpoint", new Vector3(x, y, 0f), GCheck).GetComponent<Checkpoint>();
        c.estatua = estatua;
        c.frase = frase;
        return c;
    }

    public T Chefe<T>(string prefab, Vector3 pos) where T : Chefe =>
        Instanciar("Chefes/" + prefab, pos, GChefe).GetComponent<T>();

    // ------------------------------------------------------------------ eventos (Roteiro + Gatilho)

    /// <summary>Área que dispara um roteiro quando a Kat entra.</summary>
    public Roteiro Evento(string nome, float x0, float x1, float y0 = -100f, float y1 = 200f, params Passo[] passos)
    {
        var go = Objeto(nome, new Vector3((x0 + x1) * 0.5f, y0, 0f), GEventos);
        var r = go.AddComponent<Roteiro>();
        var g = go.AddComponent<Gatilho>();
        g.tamanho = new Vector2(x1 - x0, y1 - y0);
        r.passos.AddRange(passos);
        return r;
    }

    public Roteiro Dica(float x, string texto, string quem = "Vovó Bigodinha") =>
        Evento("Dica: " + Curto(texto), x - 0.5f, x + 0.5f, -100f, 200f, P.Dica(quem, texto));

    public Roteiro Conversa(float x, params Fala[] falas) =>
        Evento("Conversa: " + (falas.Length > 0 ? falas[0].quem + " - " + Curto(falas[0].texto) : ""), x - 0.5f, x + 0.5f, -100f, 200f, P.Falar(falas));

    /// <summary>Roteiro sem área (chamado pelo começo da fase ou por um chefe vencido).</summary>
    public Roteiro Solto(string nome, params Passo[] passos)
    {
        var r = Objeto(nome, Vector3.zero, GEventos).AddComponent<Roteiro>();
        r.passos.AddRange(passos);
        return r;
    }

    public void AoComecar(params Passo[] passos) => aoComecar = Solto("Ao começar a fase", passos);

    static string Curto(string s)
    {
        s = s.Replace("\"", "");
        return s.Length > 32 ? s.Substring(0, 32) + "..." : s;
    }

    public static Fala F(string quem, string texto, string expr = "") => new Fala(quem, texto, expr);
}

/// <summary>Atalhos para criar passos de roteiro.</summary>
public static class P
{
    public static Passo Falar(params Fala[] falas) => new Passo { tipo = Passo.Tipo.Falar, falas = falas };
    public static Passo Dica(string quem, string texto) => new Passo { tipo = Passo.Tipo.Dica, falas = new[] { new Fala(quem, texto) } };
    public static Passo TextoNaKat(string texto, Color cor, float tamanho = 40f) => new Passo { tipo = Passo.Tipo.TextoNaKat, texto = texto, cor = cor, numero = tamanho };
    public static Passo TextoNoMundo(Vector3 pos, string texto, Color cor, float tamanho = 36f) => new Passo { tipo = Passo.Tipo.TextoNoMundo, texto = texto, cor = cor, numero = tamanho, posicao = pos };
    public static Passo Som(string nome, float tom = 1f) => new Passo { tipo = Passo.Tipo.TocarSom, texto = nome, numero = tom };
    public static Passo Cor(Component alvo, Color cor) => new Passo { tipo = Passo.Tipo.MudarCor, alvo = alvo.gameObject, cor = cor };
    public static Passo Sprite(Component alvo, Sprite s) => new Passo { tipo = Passo.Tipo.MudarSprite, alvo = alvo.gameObject, sprite = s };
    public static Passo Ativar(Component alvo) => new Passo { tipo = Passo.Tipo.Ativar, alvo = alvo.gameObject };
    public static Passo Fumaca(Component alvo, Vector3 desloc) => new Passo { tipo = Passo.Tipo.Fumaca, alvo = alvo.gameObject, posicao = desloc };
    public static Passo Sumir(Component alvo) => new Passo { tipo = Passo.Tipo.SumirComFumaca, alvo = alvo.gameObject };
    public static Passo Posicionar(Component alvo, Vector3 pos, Vector3 rot, Transform referencia = null) =>
        new Passo { tipo = Passo.Tipo.Posicionar, alvo = alvo.gameObject, posicao = pos, rotacao = rot, referencia = referencia };
    public static Passo Coracoes(Component alvo, int n) => new Passo { tipo = Passo.Tipo.Coracoes, alvo = alvo.gameObject, numero = n };
    public static Passo Arena(float xMin, float xMax, Vector3 posCamera) => new Passo { tipo = Passo.Tipo.TravarArena, arena = new Vector2(xMin, xMax), posicao = posCamera };
    public static Passo ComecarChefe(Chefe c) => new Passo { tipo = Passo.Tipo.ComecarChefe, chefe = c };
    public static Passo TerminarChefe() => new Passo { tipo = Passo.Tipo.TerminarChefe };
    public static Passo FimDoJogo() => new Passo { tipo = Passo.Tipo.FimDoJogo };

    public static Passo Evento(UnityAction acao)
    {
        var p = new Passo { tipo = Passo.Tipo.ChamarEvento, evento = new UnityEvent() };
        UnityEditor.Events.UnityEventTools.AddPersistentListener(p.evento, acao);
        return p;
    }
}
