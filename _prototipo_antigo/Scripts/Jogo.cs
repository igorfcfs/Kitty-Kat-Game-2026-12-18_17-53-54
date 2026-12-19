using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controla o jogo inteiro numa cena só: tela-título, opções, prólogo, mapa de Catland, fases,
/// pausa, "Soneca!", fim de fase, chefes, epílogo e créditos (fluxo do roteiro, seção 4).
/// As fases são montadas por código (<see cref="Fases"/>), então não há cenas para cada fase.
/// </summary>
public class Jogo : MonoBehaviour
{
    public enum Estado { Titulo, Opcoes, Cena, Mapa, Jogando, Pausa, Soneca, Comemorando, Resultado, Creditos }

    public static Jogo I { get; private set; }
    public static int FaseAtual { get; private set; } = 1;
    static float liberaControleEm;

    /// <summary>A Kat pode receber comandos agora? (não está em diálogo, pausa ou cena)</summary>
    public static bool PodeControlar =>
        I != null && I.estado == Estado.Jogando && !Dialogo.Aberto && Time.unscaledTime >= liberaControleEm;

    public static void LiberarControleEm(float segundos) => liberaControleEm = Time.unscaledTime + segundos;

    public Estado estado = Estado.Titulo;
    public KatController Kat { get; private set; }
    public int Estrelas { get; private set; }
    public int EstrelasNaFase { get; private set; }
    public int LacosNaFase { get; private set; }
    public float EstrelaEm { get; private set; }

    HudKat hud;
    CameraKat cam;
    Transform raizFase;
    Vector3 checkpoint;
    Estado estadoAntesOpcoes;
    int menu;
    float estadoDesde;
    int estrelasParaCoracao;

    // cenas
    List<Quadro> cena;
    int quadro;
    System.Action aoFimDaCena;
    float quadroDesde;

    // mapa
    int faseMapa = 1;
    static readonly Vector2[] PosMapa =
    {
        Vector2.zero, new Vector2(500, 340), new Vector2(780, 220), new Vector2(1140, 220), new Vector2(1420, 340),
        new Vector2(840, 700), new Vector2(1090, 620)
    };

    // resultado
    float resultadoDesde;
    bool carimbou;
    float creditosDesde;

    void Awake()
    {
        I = this;
        Application.targetFrameRate = 60;
        if (GetComponent<Som>() == null) gameObject.AddComponent<Som>();
        hud = GetComponent<HudKat>();
        if (hud == null) hud = gameObject.AddComponent<HudKat>();

        var c = Camera.main;
        if (c == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            c = go.AddComponent<Camera>();
        }
        cam = c.GetComponent<CameraKat>();
        if (cam == null) cam = c.gameObject.AddComponent<CameraKat>();
        if (c.GetComponent<AudioListener>() == null && FindAnyObjectByType<AudioListener>() == null) c.gameObject.AddComponent<AudioListener>();
        c.transform.position = new Vector3(0f, 3f, -10f);
        c.backgroundColor = new Color(0.74f, 0.9f, 1f);
    }

    void Start()
    {
        IrPara(Estado.Titulo);
        Som.Tema();
        cam.DefinirFundo("fundo_campos");
    }

    void IrPara(Estado e)
    {
        estado = e;
        estadoDesde = Time.unscaledTime;
        menu = 0;
    }

    // ------------------------------------------------------------------ laço principal

    void Update()
    {
        Efeitos.AtualizarHitStop();
        Dialogo.Atualizar();

        bool pausar = estado == Estado.Pausa || estado == Estado.Opcoes || estado == Estado.Resultado ||
                      (estado == Estado.Jogando && Dialogo.Aberto);
        if (pausar) Time.timeScale = 0f;
        else if (Time.timeScale == 0f) Time.timeScale = 1f;

        switch (estado)
        {
            case Estado.Titulo: AtualizarTitulo(); break;
            case Estado.Opcoes: AtualizarOpcoes(); break;
            case Estado.Cena: AtualizarCena(); break;
            case Estado.Mapa: AtualizarMapa(); break;
            case Estado.Jogando:
                if (!Dialogo.Aberto && Entrada.PausaApertou) { IrPara(Estado.Pausa); Som.Tocar("menu"); }
                break;
            case Estado.Pausa: AtualizarPausa(); break;
            case Estado.Soneca:
                if (Time.unscaledTime - estadoDesde > 2.5f || (Time.unscaledTime - estadoDesde > 0.6f && Entrada.PularApertou))
                    AcordarDaSoneca();
                break;
            case Estado.Resultado: AtualizarResultado(); break;
            case Estado.Creditos: AtualizarCreditos(); break;
        }
    }

    bool NavegarMenu(int itens)
    {
        if (Entrada.Cima) { menu = (menu + itens - 1) % itens; Som.Tocar("menu"); }
        if (Entrada.Baixo) { menu = (menu + 1) % itens; Som.Tocar("menu"); }
        if (Time.unscaledTime - estadoDesde < 0.2f) return false;
        if (Entrada.Confirmar) { Som.Tocar("confirma"); return true; }
        return false;
    }

    // ------------------------------------------------------------------ título e opções

    static readonly string[] MenuTitulo = { "JOGAR", "OPÇÕES", "SAIR" };

    void AtualizarTitulo()
    {
        if (!NavegarMenu(MenuTitulo.Length)) return;
        if (menu == 0)
        {
            if (!Progresso.ViuPrologo) TocarCena(Cenas.Prologo(), () => { Progresso.ViuPrologo = true; AbrirMapa(); });
            else AbrirMapa();
        }
        else if (menu == 1) { estadoAntesOpcoes = Estado.Titulo; IrPara(Estado.Opcoes); }
        else
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    const int ItensOpcoes = 7;

    void AtualizarOpcoes()
    {
        if (Entrada.Cima) { menu = (menu + ItensOpcoes - 1) % ItensOpcoes; Som.Tocar("menu"); }
        if (Entrada.Baixo) { menu = (menu + 1) % ItensOpcoes; Som.Tocar("menu"); }
        int lado = Entrada.Esquerda ? -1 : Entrada.Direita ? 1 : 0;
        bool ok = Time.unscaledTime - estadoDesde > 0.2f && Entrada.Confirmar;
        if (lado != 0 || ok)
        {
            Som.Tocar("menu", 1.2f);
            switch (menu)
            {
                case 0: Progresso.VolumeMusica += (lado == 0 ? 1 : lado) * 0.1f; if (lado == 0 && Progresso.VolumeMusica >= 1f) Progresso.VolumeMusica = 0f; break;
                case 1: Progresso.VolumeEfeitos += (lado == 0 ? 1 : lado) * 0.1f; if (lado == 0 && Progresso.VolumeEfeitos >= 1f) Progresso.VolumeEfeitos = 0f; Som.Plim(); break;
                case 2: Progresso.ModoAjudinha = !Progresso.ModoAjudinha; break;
                case 3: Progresso.TremorDeTela = !Progresso.TremorDeTela; CameraKat.Tremer(0.2f, 0.2f); break;
                case 4: if (ok) TocarCena(Cenas.Prologo(), () => IrPara(estadoAntesOpcoes == Estado.Pausa ? Estado.Pausa : Estado.Titulo)); break;
                case 5: if (ok) { Progresso.Apagar(); Dialogo.Dica("Vovó Bigodinha", "Progresso apagado. Tudo novinho!"); } break;
                case 6: if (ok) IrPara(estadoAntesOpcoes); break;
            }
        }
        if (Entrada.Voltar && Time.unscaledTime - estadoDesde > 0.2f) IrPara(estadoAntesOpcoes);
    }

    // ------------------------------------------------------------------ cenas (prólogo / epílogo)

    void TocarCena(List<Quadro> quadros, System.Action fim)
    {
        cena = quadros;
        quadro = -1;
        aoFimDaCena = fim;
        IrPara(Estado.Cena);
        Som.Tema();
        ProximoQuadro();
    }

    void ProximoQuadro()
    {
        quadro++;
        quadroDesde = Time.unscaledTime;
        if (quadro >= cena.Count) { TerminarCena(); return; }
        var q = cena[quadro];
        if (q.logo) { Som.Tocar("vitoria"); return; }
        if (q.falas != null && q.falas.Length > 0) Dialogo.Mostrar(ProximoQuadro, q.falas);
    }

    void TerminarCena()
    {
        Dialogo.Fechar();
        cena = null;
        var fim = aoFimDaCena;
        aoFimDaCena = null;
        fim?.Invoke();
    }

    void AtualizarCena()
    {
        if (cena == null) return;
        if (Entrada.PausaApertou && Time.unscaledTime - estadoDesde > 0.3f) { TerminarCena(); return; } // Esc pula a cena
        var q = quadro >= 0 && quadro < cena.Count ? cena[quadro] : null;
        if (q != null && (q.falas == null || q.falas.Length == 0))
        {
            if (Time.unscaledTime - quadroDesde > q.duracao || (Time.unscaledTime - quadroDesde > 0.5f && Entrada.Confirmar))
                ProximoQuadro();
        }
    }

    // ------------------------------------------------------------------ mapa

    void AbrirMapa()
    {
        LimparFase();
        IrPara(Estado.Mapa);
        Som.Tema();
        faseMapa = Mathf.Clamp(faseMapa, 1, Progresso.FaseLiberada);
        if (!Progresso.Concluida(faseMapa) && faseMapa < Progresso.FaseLiberada) faseMapa = Progresso.FaseLiberada;
    }

    void AtualizarMapa()
    {
        int lib = Progresso.FaseLiberada;
        if ((Entrada.Direita || Entrada.Cima) && faseMapa < lib) { faseMapa++; Som.Tocar("menu"); }
        if ((Entrada.Esquerda || Entrada.Baixo) && faseMapa > 1) { faseMapa--; Som.Tocar("menu"); }
        if (Time.unscaledTime - estadoDesde < 0.3f) return;
        if (Entrada.Confirmar) { Som.Tocar("confirma"); IniciarFase(faseMapa); }
        else if (Entrada.Voltar) IrPara(Estado.Titulo);
    }

    // ------------------------------------------------------------------ fases

    void LimparFase()
    {
        Time.timeScale = 1f;
        Dialogo.Fechar();
        Efeitos.Limpar();
        if (raizFase != null)
        {
            raizFase.gameObject.SetActive(false);
            Destroy(raizFase.gameObject);
            raizFase = null;
        }
        Kat = null;
        Chefe.Atual = null;
        if (cam != null) cam.Configurar(null, new Rect(-1000, -1000, 2000, 2000), false, "fundo_campos");
    }

    public void IniciarFase(int fase)
    {
        LimparFase();
        FaseAtual = fase;
        faseMapa = fase;
        raizFase = new GameObject("Fase " + fase + " - " + Fases.Nomes[fase]).transform;
        var c = new Construtor(raizFase);
        Fases.Construir(fase, c);

        Kat = KatController.Criar(c.inicioKat, raizFase);
        Kat.limiteEsquerdo = c.limites.xMin + 0.4f;
        Kat.limiteDireito = c.limites.xMax - 0.4f;
        Kat.alturaMorte = c.alturaMorte;
        foreach (var a in c.aoCriarKat) a(Kat);

        checkpoint = c.inicioKat;
        Estrelas = 0;
        estrelasParaCoracao = 0;
        EstrelasNaFase = c.estrelasNaFase;
        LacosNaFase = 0;
        cam.Configurar(Kat.transform, c.limites, c.vertical, c.fundo);
        Som.DaFase(fase);
        IrPara(Estado.Jogando);
        hud.MostrarTitulo(fase == 6 ? "Chefe final: Barão Gravatão" : "Fase " + fase + " · " + Fases.Nomes[fase]);
        LiberarControleEm(0.3f);
        c.aoComecar?.Invoke();
    }

    public void GanharEstrelas(int n)
    {
        Estrelas += n;
        EstrelaEm = Time.unscaledTime;
        estrelasParaCoracao += n;
        if (estrelasParaCoracao >= 100 && Kat != null)
        {
            estrelasParaCoracao -= 100;
            Kat.GanharCoracaoExtra();
            Efeitos.Texto(Kat.transform.position + Vector3.up * 2.4f, "Coração extra!", Arte.Rosa, 50f, 1.5f);
            Som.Tocar("harpa");
        }
    }

    public void PegarLaco(int indice)
    {
        LacosNaFase |= 1 << indice;
        Progresso.GuardarLacos(FaseAtual, 1 << indice); // salva na hora: não pune quem tira soneca
    }

    public void SalvarCheckpoint(Vector3 pos)
    {
        checkpoint = pos;
    }

    public void KatDormiu()
    {
        StartCoroutine(Soneca());
    }

    IEnumerator Soneca()
    {
        yield return new WaitForSeconds(1.4f);
        Som.Tocar("zzz");
        IrPara(Estado.Soneca);
    }

    void AcordarDaSoneca()
    {
        Projetil.LimparTodos();
        Inimigo.ReiniciarTodos();
        Solido.RestaurarTodos();
        if (Kat != null) Kat.Reviver(checkpoint);
        if (Chefe.Atual != null) Chefe.Atual.Reiniciar();
        IrPara(Estado.Jogando);
        LiberarControleEm(0.3f);
    }

    public void TravarArena(float xMin, float xMax, Vector3 posCamera)
    {
        if (Kat != null) { Kat.limiteEsquerdo = xMin; Kat.limiteDireito = xMax; }
        cam.Fixar(posCamera);
        // a arena vira o checkpoint
        checkpoint = new Vector3(Mathf.Clamp(Kat != null ? Kat.transform.position.x : xMin + 1f, xMin + 0.5f, xMax - 0.5f),
            Kat != null ? Kat.transform.position.y : 0f, 0f);
    }

    public void ComecarChefe(Chefe c)
    {
        Chefe.Atual = c;
        c.Comecar();
        Som.Tocar("ei", 0.7f);
    }

    public void TerminarChefe()
    {
        Projetil.LimparTodos();
    }

    public void FimDeFase()
    {
        if (estado != Estado.Jogando) return;
        IrPara(Estado.Comemorando);
        Kat?.Comemorar();
        Som.Tocar("vitoria");
        StartCoroutine(Comemoracao());
    }

    IEnumerator Comemoracao()
    {
        // dancinha da Cartela de Amor com confete de corações
        float t = 0f;
        while (t < 2.6f)
        {
            t += Time.deltaTime;
            if (Kat != null && Random.value < 0.25f)
                Efeitos.Coracoes(Kat.transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(1f, 3f), 0f), 1, 3f);
            yield return null;
        }
        Progresso.Concluir(FaseAtual);
        resultadoDesde = Time.unscaledTime;
        carimbou = false;
        IrPara(Estado.Resultado);
        Som.Tema(0.7f);
    }

    void AtualizarResultado()
    {
        if (Time.unscaledTime - resultadoDesde < 1.8f) return;
        if (Entrada.Confirmar || Entrada.PularApertou)
        {
            Som.Tocar("confirma");
            Time.timeScale = 1f;
            faseMapa = Mathf.Min(FaseAtual + 1, Progresso.TotalFases);
            AbrirMapa();
        }
    }

    /// <summary>Barão vencido: epílogo, créditos e volta ao mapa.</summary>
    public void FimDoJogo()
    {
        Progresso.Concluir(6);
        StartCoroutine(FimDoJogoRotina());
    }

    IEnumerator FimDoJogoRotina()
    {
        IrPara(Estado.Comemorando);
        Kat?.Comemorar();
        yield return new WaitForSeconds(2f);
        LimparFase();
        TocarCena(Cenas.Epilogo(), () =>
        {
            creditosDesde = Time.unscaledTime;
            IrPara(Estado.Creditos);
            Som.Tema();
        });
    }

    void AtualizarCreditos()
    {
        float t = Time.unscaledTime - creditosDesde;
        if (t > 4f && (Entrada.Confirmar || Entrada.PausaApertou)) { faseMapa = 6; AbrirMapa(); }
        else if (t > 32f) { faseMapa = 6; AbrirMapa(); }
    }

    // ------------------------------------------------------------------ pausa

    static readonly string[] MenuPausa = { "CONTINUAR", "OPÇÕES", "VOLTAR AO MAPA" };

    void AtualizarPausa()
    {
        if (Entrada.PausaApertou && Time.unscaledTime - estadoDesde > 0.2f) { IrPara(Estado.Jogando); return; }
        if (!NavegarMenu(MenuPausa.Length)) return;
        if (menu == 0) IrPara(Estado.Jogando);
        else if (menu == 1) { estadoAntesOpcoes = Estado.Pausa; IrPara(Estado.Opcoes); }
        else AbrirMapa();
    }

    // ------------------------------------------------------------------ desenho

    void OnGUI()
    {
        UIKat.Comecar();
        float W = UIKat.Largura, H = UIKat.Altura;

        switch (estado)
        {
            case Estado.Titulo: DesenharTitulo(W, H); break;
            case Estado.Opcoes:
                if (estadoAntesOpcoes == Estado.Titulo) UIKat.Fundo("fundo_campos");
                else { hud.Desenhar(this); UIKat.Retangulo(new Rect(0, 0, W, H), new Color(0.1f, 0.05f, 0.15f, 0.5f)); }
                DesenharOpcoes(W, H);
                break;
            case Estado.Cena: DesenharCena(W, H); break;
            case Estado.Mapa: DesenharMapa(W, H); break;
            case Estado.Jogando:
            case Estado.Comemorando:
                DesenharTextosDoMundo();
                hud.Desenhar(this);
                break;
            case Estado.Pausa:
                hud.Desenhar(this);
                DesenharPausa(W, H);
                break;
            case Estado.Soneca: DesenharSoneca(W, H); break;
            case Estado.Resultado: DesenharResultado(W, H); break;
            case Estado.Creditos: DesenharCreditos(W, H); break;
        }
        Dialogo.Desenhar();
    }

    void DesenharTextosDoMundo()
    {
        var c = Camera.main;
        if (c == null) return;
        for (int i = Efeitos.Textos.Count - 1; i >= 0; i--)
        {
            var t = Efeitos.Textos[i];
            float k = (Time.time - t.nasceu) / t.dura;
            if (k >= 1f || string.IsNullOrEmpty(t.texto)) { Efeitos.Textos.RemoveAt(i); continue; }
            var s = c.WorldToScreenPoint(t.pos + Vector3.up * k * 0.8f);
            if (s.z < 0f) continue;
            float x = s.x / UIKat.Escala, y = (Screen.height - s.y) / UIKat.Escala;
            float pulo = k < 0.15f ? 1f + (0.15f - k) * 3f : 1f;
            UIKat.Texto(new Rect(x - 400, y - 40, 800, 80), t.texto, (int)(t.tamanho * pulo), t.cor, TextAnchor.MiddleCenter, false, 4f, 1f - Mathf.Max(0f, k - 0.7f) / 0.3f);
        }
    }

    void DesenharTitulo(float W, float H)
    {
        UIKat.Fundo("fundo_campos");
        UIKat.Logo(new Vector2(W * 0.5f, 210f), 190f);
        var a = Arte.Dados;
        // Kat parada; a cada 5 s acena com a Cartela de Amor
        float ciclo = Mathf.Repeat(Time.unscaledTime, 5f);
        Sprite s = ciclo > 4f ? Arte.Quadro(a.amor, 1 + (int)((ciclo - 4f) * 8f) % 3) : Arte.Quadro(a.idle, (int)(Time.unscaledTime * 6f) % Mathf.Max(1, a.idle.Length));
        UIKat.SpriteNaBase(new Vector2(W * 0.5f - 420f, H - 60f), 520f, s, Color.white);
        for (int i = 0; i < MenuTitulo.Length; i++)
            UIKat.Botao(new Rect(W * 0.5f + 80f, 450f + i * 150f, 420f, 120f), MenuTitulo[i], menu == i);
        UIKat.Texto(new Rect(0, H - 60, W - 30, 50), "Setas: escolher · Espaço/Enter: confirmar", 26, Color.white, TextAnchor.MiddleRight, false, 3f);
    }

    void DesenharOpcoes(float W, float H)
    {
        var r = new Rect(W * 0.5f - 520f, 110f, 1040f, 860f);
        UIKat.Painel(r);
        UIKat.Texto(new Rect(r.x, r.y + 30, r.width, 80), "Opções", 72, Arte.Rosa);
        string[] nomes = { "Música", "Efeitos", "Modo Ajudinha", "Tremor de tela", "Ver o prólogo", "Apagar progresso", "Voltar" };
        string[] valores =
        {
            Barra(Progresso.VolumeMusica), Barra(Progresso.VolumeEfeitos),
            Progresso.ModoAjudinha ? "Sim (5 corações)" : "Não", Progresso.TremorDeTela ? "Ligado" : "Desligado", "", "", ""
        };
        for (int i = 0; i < nomes.Length; i++)
        {
            float y = r.y + 150 + i * 95;
            bool f = menu == i;
            if (f) UIKat.Retangulo(new Rect(r.x + 50, y - 8, r.width - 100, 80), new Color(1f, 0.31f, 0.64f, 0.25f));
            UIKat.Texto(new Rect(r.x + 90, y, 500, 64), (f ? "> " : "") + nomes[i], f ? 46 : 42, f ? Arte.Rosa : Color.white, TextAnchor.MiddleLeft);
            UIKat.Texto(new Rect(r.x + 560, y, 420, 64), valores[i], 40, Arte.Amarelo, TextAnchor.MiddleLeft);
        }
        UIKat.Texto(new Rect(r.x, r.yMax - 70, r.width, 50), "Esquerda/Direita muda · Esc volta", 28, Color.white);
    }

    static string Barra(float v)
    {
        int n = Mathf.RoundToInt(v * 10f);
        return new string('|', n) + new string('.', 10 - n) + "  " + Mathf.RoundToInt(v * 100f) + "%";
    }

    void DesenharCena(float W, float H)
    {
        if (cena == null || quadro < 0 || quadro >= cena.Count) return;
        var q = cena[quadro];
        UIKat.Retangulo(new Rect(0, 0, W, H), Color.black);
        var antes = GUI.color;
        float fade = Mathf.Clamp01((Time.unscaledTime - quadroDesde) / 0.4f);
        UIKat.Fundo(q.fundo, fade);
        if (q.corFundo != Color.white) UIKat.Retangulo(new Rect(0, 0, W, H), new Color(0.5f, 0.5f, 0.55f, 0.45f * fade));
        foreach (var f in q.figuras)
        {
            var qs = f.quadros();
            if (qs == null || qs.Length == 0) continue;
            var s = qs[(int)(Time.unscaledTime * f.fps) % qs.Length];
            float bob = f.flutua ? Mathf.Sin(Time.unscaledTime * 2f) * 12f : 0f;
            var c = f.cor; c.a *= fade;
            UIKat.SpriteNaBase(new Vector2(f.x * W, f.y * H + bob), f.altura * H, s, c, f.espelhar);
        }
        if (q.logo)
        {
            UIKat.Logo(new Vector2(W * 0.5f, 260f), 200f);
            for (int i = 0; i < 12; i++)
            {
                float a = i / 12f * Mathf.PI * 2f + Time.unscaledTime;
                float rr = 300f + Mathf.Repeat(Time.unscaledTime * 120f + i * 40f, 400f);
                UIKat.SpriteCentro(new Vector2(W * 0.5f + Mathf.Cos(a) * rr, 300f + Mathf.Sin(a) * rr * 0.5f), 60f, Arte.S("coracao_mini"), Color.white);
            }
        }
        GUI.color = antes;
        UIKat.Texto(new Rect(0, 15, W - 30, 40), "Esc: pular cena", 24, Color.white, TextAnchor.UpperRight, false, 3f);
    }

    void DesenharMapa(float W, float H)
    {
        var s = Arte.S("fundo_mapa");
        float esc = Mathf.Max(W / s.textureRect.width, H / s.textureRect.height);
        float ox = (W - s.textureRect.width * esc) * 0.5f, oy = (H - s.textureRect.height * esc) * 0.5f;
        UIKat.Fundo("fundo_mapa");
        UIKat.Texto(new Rect(0, 20, W, 90), "Mapa de Catland", 72, Arte.Rosa);

        int lib = Progresso.FaseLiberada;
        Vector2 P(int i) => new Vector2(ox + PosMapa[i].x * esc, oy + PosMapa[i].y * esc);
        // caminho tracejado
        for (int i = 1; i < 6; i++)
        {
            var a = P(i); var b = P(i + 1);
            for (int d = 1; d < 8; d++)
            {
                var p = Vector2.Lerp(a, b, d / 8f);
                UIKat.Retangulo(new Rect(p.x - 6, p.y - 6, 12, 12), i < lib ? Arte.Rosa : new Color(0.55f, 0.55f, 0.6f));
            }
        }
        for (int i = 1; i <= 6; i++)
        {
            var p = P(i);
            bool liberada = i <= lib, ok = Progresso.Concluida(i);
            UIKat.SpriteCentro(p, 110f, Arte.S("ui_retrato"), liberada ? Color.white : new Color(0.6f, 0.6f, 0.65f));
            UIKat.Texto(new Rect(p.x - 60, p.y - 60, 120, 120), i == 6 ? "!" : i.ToString(), 60, liberada ? Arte.Rosa : Color.gray);
            if (ok) UIKat.SpriteCentro(p + new Vector2(42, -42), 50f, Arte.S("ui_estrela"), Color.white);
        }
        // Kat andando no mapa
        var kp = P(faseMapa);
        var a2 = Arte.Dados;
        UIKat.SpriteNaBase(kp + new Vector2(0, -50 + Mathf.Sin(Time.unscaledTime * 6f) * 6f), 170f, Arte.Quadro(a2.andar, (int)(Time.unscaledTime * 10f) % Mathf.Max(1, a2.andar.Length)), Color.white);

        // bolha com nome e laços
        var r = new Rect(W * 0.5f - 430f, H - 250f, 860f, 210f);
        UIKat.Painel(r);
        UIKat.Texto(new Rect(r.x, r.y + 25, r.width, 60), faseMapa == 6 ? "Chefe final: Barão Gravatão" : "Fase " + faseMapa + " · " + Fases.Nomes[faseMapa], 48, Arte.Rosa);
        if (faseMapa <= 5)
        {
            int n = Progresso.ContarLacos(faseMapa);
            for (int i = 0; i < 3; i++)
                UIKat.SpriteCentro(new Vector2(r.center.x - 80 + i * 80, r.y + 125), 64f, Arte.S((Progresso.Lacos(faseMapa) & (1 << i)) != 0 ? "laco" : "ui_laco_vazio"), Color.white);
            UIKat.Texto(new Rect(r.center.x + 150, r.y + 100, 200, 50), n + "/3", 40, Arte.Amarelo, TextAnchor.MiddleLeft);
        }
        else UIKat.Texto(new Rect(r.x, r.y + 100, r.width, 50), "A Sala da Presidência te espera...", 36, Color.white);
        UIKat.Texto(new Rect(0, H - 40, W - 30, 36), "Setas: escolher · Espaço: entrar · Esc: título", 24, Color.white, TextAnchor.MiddleRight, false, 3f);
    }

    void DesenharPausa(float W, float H)
    {
        UIKat.Retangulo(new Rect(0, 0, W, H), new Color(0.1f, 0.05f, 0.15f, 0.5f));
        UIKat.SpriteNaBase(new Vector2(W * 0.5f - 430f, H * 0.5f + 160f), 260f, Arte.Quadro(Arte.Dados.queda, 5), Color.white);
        UIKat.Texto(new Rect(W * 0.5f - 560f, H * 0.5f - 180f, 300, 60), "Zzz...", 44, Color.white);
        UIKat.Texto(new Rect(0, 150, W, 100), "Pausa", 90, Arte.Rosa);
        for (int i = 0; i < MenuPausa.Length; i++)
            UIKat.Botao(new Rect(W * 0.5f - 260f, 340f + i * 160f, 520f, 120f), MenuPausa[i], menu == i);
    }

    void DesenharSoneca(float W, float H)
    {
        UIKat.Retangulo(new Rect(0, 0, W, H), new Color(0.08f, 0.1f, 0.24f));
        Random.State st = Random.state;
        Random.InitState(7);
        for (int i = 0; i < 60; i++)
        {
            float x = Random.value * W, y = Random.value * H * 0.7f, sz = Random.Range(10f, 26f);
            UIKat.SpriteCentro(new Vector2(x, y), sz * (0.8f + 0.2f * Mathf.Sin(Time.unscaledTime * 3f + i)), Arte.S("estrela_mini"), new Color(1, 1, 1, 0.8f));
        }
        Random.state = st;
        UIKat.SpriteNaBase(new Vector2(W * 0.5f, H * 0.78f), 320f, Arte.Quadro(Arte.Dados.queda, 5), Color.white);
        for (int i = 0; i < 3; i++)
        {
            float k = Mathf.Repeat(Time.unscaledTime * 0.6f + i / 3f, 1f);
            UIKat.Texto(new Rect(W * 0.5f + 80 + k * 120, H * 0.55f - k * 200, 120, 80), "Z", (int)(30 + k * 40), Color.white, TextAnchor.MiddleCenter, false, 3f, 1f - k);
        }
        UIKat.Texto(new Rect(0, 120, W, 160), "Soneca!", 130, Arte.Amarelo);
        UIKat.Texto(new Rect(0, 280, W, 80), "Kat já descansou. Vamos de novo?", 52, Color.white);
    }

    void DesenharResultado(float W, float H)
    {
        hud.Desenhar(this);
        UIKat.Retangulo(new Rect(0, 0, W, H), new Color(0.1f, 0.05f, 0.15f, 0.45f));
        var r = new Rect(W * 0.5f - 560f, 120f, 1120f, 820f);
        UIKat.Painel(r);
        float t = Time.unscaledTime - resultadoDesde;
        UIKat.Texto(new Rect(r.x, r.y + 40, r.width, 90), FaseAtual == 6 ? "Barão vencido!" : "Fase completa!", 80, Arte.Rosa);
        UIKat.Texto(new Rect(r.x, r.y + 130, r.width, 60), Fases.Nomes[FaseAtual], 44, Color.white);

        int mostra = Mathf.Min(Estrelas, (int)(t * 40f));
        UIKat.SpriteCentro(new Vector2(r.x + 300, r.y + 300), 110f, Arte.S("ui_estrela"), Color.white);
        UIKat.Texto(new Rect(r.x + 380, r.y + 260, 600, 80), "x " + mostra.ToString("000") + (EstrelasNaFase > 0 ? "   (" + EstrelasNaFase + " na fase)" : ""), 56, Arte.Amarelo, TextAnchor.MiddleLeft);
        for (int i = 0; i < 3; i++)
        {
            bool tem = (Progresso.Lacos(FaseAtual) & (1 << i)) != 0;
            bool aparece = t > 0.6f + i * 0.25f;
            UIKat.SpriteCentro(new Vector2(r.x + 300 + i * 130, r.y + 450), aparece ? 100f : 0f, Arte.S(tem ? "laco" : "ui_laco_vazio"), Color.white);
        }
        UIKat.Texto(new Rect(r.x + 700, r.y + 420, 300, 60), Progresso.ContarLacos(FaseAtual) + "/3", 50, Arte.Amarelo, TextAnchor.MiddleLeft);

        if (t > 1.3f)
        {
            // carimbo "FOFURA APROVADA!" (paródia dos carimbos do vilão)
            float k = Mathf.Clamp01((t - 1.3f) / 0.15f);
            float esc = Mathf.Lerp(2.2f, 1f, k);
            var antes = GUI.matrix;
            var centro = new Vector2(r.center.x, r.y + 640);
            GUIUtility.RotateAroundPivot(-8f, centro * UIKat.Escala);
            var rr = new Rect(centro.x - 360 * esc, centro.y - 70 * esc, 720 * esc, 140 * esc);
            UIKat.Retangulo(new Rect(rr.x - 8, rr.y - 8, rr.width + 16, rr.height + 16), new Color(0.31f, 0.84f, 0.65f, k));
            UIKat.Retangulo(rr, new Color(1f, 0.96f, 0.9f, k));
            UIKat.Texto(rr, "FOFURA APROVADA!", (int)(64 * esc), new Color(0.2f, 0.7f, 0.5f), TextAnchor.MiddleCenter, false, 3f, k);
            GUI.matrix = antes;
            if (k >= 1f && !carimbou) { carimbou = true; Som.Tocar("carimbo"); CameraKat.Tremer(0.1f, 0.1f); }
        }
        if (t > 1.8f && Mathf.Repeat(Time.unscaledTime * 2f, 1f) < 0.7f)
            UIKat.Texto(new Rect(r.x, r.yMax - 80, r.width, 50), "Aperte PULAR para continuar", 34, Color.white);
    }

    void DesenharCreditos(float W, float H)
    {
        UIKat.Retangulo(new Rect(0, 0, W, H), new Color(0.08f, 0.1f, 0.24f));
        float t = Time.unscaledTime - creditosDesde;
        var linhas = Cenas.Creditos;
        float y0 = H - t * 60f;
        for (int i = 0; i < linhas.Length; i++)
        {
            float y = y0 + i * 70f;
            if (y < -80 || y > H + 80) continue;
            bool titulo = i + 1 < linhas.Length && linhas[i] != "" && (i == 0 || linhas[i - 1] == "");
            UIKat.Texto(new Rect(W * 0.35f, y, W * 0.65f - 40, 70), linhas[i], titulo ? 46 : 38, titulo ? Arte.Rosa : Color.white);
        }
        // Kat dormindo (fim da Queda) em loop calmo
        float resp = 1f + Mathf.Sin(Time.unscaledTime * 1.5f) * 0.02f;
        UIKat.SpriteNaBase(new Vector2(W * 0.18f, H * 0.85f), 300f * resp, Arte.Quadro(Arte.Dados.queda, 5), Color.white);
        UIKat.Texto(new Rect(W * 0.18f + 60, H * 0.5f - Mathf.Repeat(t * 30f, 80f), 100, 60), "z", 50, Color.white, TextAnchor.MiddleCenter, false, 3f, 0.8f);

        if (Progresso.KatDourada && t > 24f)
        {
            UIKat.Painel(new Rect(W * 0.5f - 450, H * 0.5f - 120, 900, 240));
            UIKat.Texto(new Rect(W * 0.5f - 450, H * 0.5f - 120, 900, 240), "Kat Dourada desbloqueada!", 64, Arte.Amarelo);
        }
    }
}
