using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Cria os prefabs do jogo em Assets/Prefabs (Kat, inimigos, chefes, itens, peças de cenário, NPCs e a interface).
/// Depois de criados, edite os prefabs à vontade: as cenas usam instâncias deles.
/// </summary>
public static class GeradorPrefabs
{
    public const string Dir = "Assets/Prefabs/";

    public static string Caminho(string relativo) => Dir + relativo + ".prefab";
    public static GameObject Carregar(string relativo) => AssetDatabase.LoadAssetAtPath<GameObject>(Caminho(relativo));

    public static void CriarTodos()
    {
        foreach (var p in new[] { "Prefabs", "Prefabs/Personagens", "Prefabs/Personagens/NPCs", "Prefabs/Inimigos", "Prefabs/Chefes",
                                   "Prefabs/Itens", "Prefabs/Cenario", "Prefabs/UI", "Prefabs/Sistema" })
            Pasta("Assets/" + p);

        Kat();
        Inimigos();
        Itens();
        Cenario();
        Npcs();
        Chefes();
        Sistema();
        GeradorUIPrefabs.CriarTodos();
        AssetDatabase.SaveAssets();
    }

    public static void Pasta(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string pai = Path.GetDirectoryName(path).Replace('\\', '/');
        Pasta(pai);
        AssetDatabase.CreateFolder(pai, Path.GetFileName(path));
    }

    public static GameObject Salvar(GameObject temp, string relativo)
    {
        var p = PrefabUtility.SaveAsPrefabAsset(temp, Caminho(relativo));
        Object.DestroyImmediate(temp);
        return p;
    }

    /// <summary>Objeto com sprite numa altura (em unidades do mundo).</summary>
    public static SpriteRenderer SpriteObj(string nome, string sprite, float altura, int ordem, Transform pai = null)
    {
        var go = new GameObject(nome);
        if (pai != null) go.transform.SetParent(pai, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = UIK.S(sprite);
        sr.sortingOrder = ordem;
        if (sr.sprite != null)
        {
            float h = sr.sprite.bounds.size.y;
            if (h > 0f) go.transform.localScale = Vector3.one * (altura / h);
        }
        return sr;
    }

    // ------------------------------------------------------------------ Kat

    static void Kat()
    {
        var a = UIK.Arte;
        var raiz = new GameObject("Kat");
        var vis = new GameObject("Visual");
        vis.transform.SetParent(raiz.transform, false);
        var sr = vis.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 20;
        sr.sprite = UIK.Q(a != null ? a.idle : null, 0);
        var an = vis.AddComponent<Animator>();
        an.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Kat/Kat.controller");
        var k = raiz.AddComponent<KatController>();
        vis.transform.localScale = Vector3.one * k.escalaVisual;
        Salvar(raiz, "Personagens/Kat");
    }

    // ------------------------------------------------------------------ inimigos

    static void Inimigo<T>(string nome, string sprite, float altura, System.Action<T> ajuste = null) where T : Inimigo
    {
        var sr = SpriteObj(nome, sprite, altura, 8);
        var b = sr.sprite != null ? sr.sprite.bounds.size : Vector3.one;
        float largura = altura * b.x / Mathf.Max(0.01f, b.y);
        var ini = sr.gameObject.AddComponent<T>();
        ini.tamanho = new Vector2(largura * 0.7f, altura * 0.8f);
        ini.esquerda = -3f;
        ini.direita = 3f;
        ajuste?.Invoke(ini);
        Salvar(sr.gameObject, "Inimigos/" + nome);
    }

    static void Inimigos()
    {
        Inimigo<InimigoSlime>("Grudinho", "grudinho", 0.85f);
        Inimigo<InimigoSlime>("GrudinhoCola", "grudinho_cola", 0.85f);
        Inimigo<Ratobo>("Ratobo", "ratobo", 1.0f);
        Inimigo<CorvoClipe>("CorvoClipe", "corvo", 0.9f);
        Inimigo<PomboCarimbo>("PomboCarimbo", "pombo", 0.95f);
        Inimigo<CaoGravata>("CaoGravata", "cao", 1.6f);
        Inimigo<NinjaShuriken>("NinjaShuriken", "ninja_vermelho", 1.3f);
        Inimigo<NinjaKunai>("NinjaKunai", "ninja_azul", 1.3f);
        Inimigo<NinjaSombra>("NinjaSombra", "ninja_roxo", 1.3f);
    }

    // ------------------------------------------------------------------ itens

    static void Item(string nome, Coletavel.Tipo tipo, string sprite, float altura, float raio = 0.55f)
    {
        var sr = SpriteObj(nome, sprite, altura, 6);
        var c = sr.gameObject.AddComponent<Coletavel>();
        c.tipo = tipo;
        c.flutua = tipo != Coletavel.Tipo.Fita && tipo != Coletavel.Tipo.Carimbo;
        c.raio = raio;
        Salvar(sr.gameObject, "Itens/" + nome);
    }

    static void Itens()
    {
        Item("Estrela", Coletavel.Tipo.Estrela, "estrela", 0.6f);
        Item("Coracao", Coletavel.Tipo.Coracao, "coracao", 0.6f);
        Item("LacoDourado", Coletavel.Tipo.Laco, "laco", 0.8f);
        Item("FitaDoNovelo", Coletavel.Tipo.Fita, "fita", 2.2f, 0.9f);
        Item("Carimbo", Coletavel.Tipo.Carimbo, "carimbo", 0.7f);
    }

    // ------------------------------------------------------------------ cenário

    /// <summary>Bloco sólido: a raiz fica no centro; o desenho é o filho "Visual" (Sliced, acompanha o tamanho).</summary>
    public static GameObject BlocoTemp(string nome, string sprite, Vector2 tam, Solido.Tipo tipo)
    {
        var go = new GameObject(nome);
        var vis = new GameObject("Visual");
        vis.transform.SetParent(go.transform, false);
        var sr = vis.AddComponent<SpriteRenderer>();
        sr.sprite = UIK.S(sprite);
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = tam;
        sr.sortingOrder = tipo == Solido.Tipo.MaoUnica ? 2 : 1;
        var s = go.AddComponent<Solido>();
        s.tipo = tipo;
        s.tamanho = tam;
        return go;
    }

    static void Cenario()
    {
        Salvar(BlocoTemp("Bloco", "chao_campos", new Vector2(4f, 1f), Solido.Tipo.Solido), "Cenario/Bloco");
        Salvar(BlocoTemp("PlataformaMaoUnica", "galho", new Vector2(3f, 0.45f), Solido.Tipo.MaoUnica), "Cenario/PlataformaMaoUnica");

        // cogumelo-mola
        {
            var go = BlocoTemp("Cogumelo", "chao_bosque", new Vector2(1.2f, 0.9f), Solido.Tipo.Solido);
            var vis = go.transform.Find("Visual").GetComponent<SpriteRenderer>();
            vis.drawMode = SpriteDrawMode.Simple;
            vis.sprite = UIK.S("cogumelo");
            vis.sortingOrder = 3;
            vis.transform.localScale = Vector3.one * (1.1f / Mathf.Max(0.01f, vis.sprite != null ? vis.sprite.bounds.size.y : 1f));
            go.GetComponent<Solido>().mola = 1.35f;
            Salvar(go, "Cenario/Cogumelo");
        }

        Quebravel("NoveloBloco", "novelo_bloco", false);
        Quebravel("PilhaDePastas", "pastas", true);

        var cp = SpriteObj("Checkpoint", "checkpoint", 2.4f, 4);
        cp.gameObject.AddComponent<Checkpoint>();
        Salvar(cp.gameObject, "Cenario/Checkpoint");
    }

    static void Quebravel(string nome, string sprite, bool soChute)
    {
        var go = BlocoTemp(nome, "chao_bosque", Vector2.one, Solido.Tipo.Solido);
        var vis = go.transform.Find("Visual").GetComponent<SpriteRenderer>();
        vis.drawMode = SpriteDrawMode.Simple;
        vis.sprite = UIK.S(sprite);
        vis.sortingOrder = 3;
        vis.transform.localScale = Vector3.one * (1f / Mathf.Max(0.01f, vis.sprite != null ? vis.sprite.bounds.size.y : 1f));
        var q = go.AddComponent<Quebravel>();
        q.soChute = soChute;
        Salvar(go, "Cenario/" + nome);
    }

    // ------------------------------------------------------------------ NPCs e chefes

    static void Npc(string nome, string sprite, float altura, bool estatua = false)
    {
        var sr = SpriteObj(nome, sprite, altura, 7);
        var f = sr.gameObject.AddComponent<Figurante>();
        f.estatua = estatua;
        Salvar(sr.gameObject, "Personagens/NPCs/" + nome);
    }

    static void Npcs()
    {
        Npc("Pipoca", "pipoca", 1.2f);
        Npc("GatinhoEstatua", "gatinho", 1.3f, true);
        Npc("Lenhador", "lenhador", 1.4f);
        Npc("Sombrinha", "sombrinha", 1.3f);
        Npc("RoboRecepcao", "robo", 1.6f);
    }

    static GameObject ChefeTemp(string nome, string sprite, float altura)
    {
        var go = new GameObject(nome);
        SpriteObj("Visual", sprite, altura, 12, go.transform);
        return go;
    }

    static void Chefes()
    {
        var m = ChefeTemp("MestraNanquim", "mestra", 2.3f);
        m.AddComponent<ChefeMestraNanquim>();
        Salvar(m, "Chefes/MestraNanquim");

        var b = ChefeTemp("BaraoGravatao", "barao", 3.3f);
        var cb = b.AddComponent<ChefeBarao>();
        cb.prefabPombo = Carregar("Inimigos/PomboCarimbo").GetComponent<PomboCarimbo>();
        cb.prefabCarimbo = Carregar("Itens/Carimbo").GetComponent<Coletavel>();
        Salvar(b, "Chefes/BaraoGravatao");
    }

    // ------------------------------------------------------------------ sistema

    static void Sistema()
    {
        var som = new GameObject("Som");
        som.AddComponent<Som>();
        Salvar(som, "Sistema/Som");
    }
}
