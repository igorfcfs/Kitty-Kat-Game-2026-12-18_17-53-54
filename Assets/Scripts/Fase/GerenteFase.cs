using System.Collections;
using UnityEngine;

/// <summary>
/// Cérebro de uma cena de fase: liga a Kat à câmera e ao HUD, conta estrelas e laços,
/// cuida da pausa, da "Soneca!" (morte), do checkpoint, dos chefes e do fim da fase (roteiro, seção 4).
/// Tudo o que a fase tem (chão, inimigos, itens, conversas) já está salvo na própria cena.
/// </summary>
public class GerenteFase : MonoBehaviour
{
    public enum Estado { Jogando, Pausa, Soneca, Comemorando, Resultado }

    public static GerenteFase I { get; private set; }
    public static int FaseAtual => I != null ? I.numero : 1;
    static float liberaControleEm;

    /// <summary>A Kat pode receber comandos agora? (não está em diálogo, pausa ou cena)</summary>
    public static bool PodeControlar =>
        I != null && I.estado == Estado.Jogando && !Dialogo.Aberto && Time.unscaledTime >= liberaControleEm;

    public static void LiberarControleEm(float segundos) => liberaControleEm = Time.unscaledTime + segundos;

    [Header("Fase")]
    [Range(1, 6)] public int numero = 1;
    public string nome = "Campos do Ronrom";
    [Tooltip("Área onde a câmera pode andar e a Kat pode ir (x, y, largura, altura).")]
    public Rect limites = new Rect(0f, -6f, 200f, 30f);
    [Tooltip("Abaixo desta altura a Kat caiu no buraco.")]
    public float alturaMorte = -8f;
    [Tooltip("Fase vertical (Torre): a câmera não desce além do último andar.")]
    public bool vertical;

    [Header("Ligações da cena")]
    public KatController kat;
    public CameraKat cam;
    public UIFase ui;
    [Tooltip("Conversa/evento que roda assim que a fase começa (opcional).")]
    public Roteiro aoComecar;

    public Estado estado { get; private set; } = Estado.Jogando;
    public KatController Kat => kat;
    public int Estrelas { get; private set; }
    public int EstrelasNaFase { get; private set; }
    public int LacosNaFase { get; private set; }
    public float EstrelaEm { get; private set; } = -10f;
    public float EstadoDesde { get; private set; }

    Vector3 checkpoint;
    int estrelasParaCoracao;
    bool saindo;

    void Awake()
    {
        I = this;
#if UNITY_WEBGL && !UNITY_EDITOR
        Application.targetFrameRate = -1; // no navegador quem marca o ritmo é a tela
#else
        Application.targetFrameRate = 60;
#endif
        Time.timeScale = 1f;
        if (kat == null) kat = FindAnyObjectByType<KatController>();
        if (cam == null) cam = FindAnyObjectByType<CameraKat>();
        if (ui == null) ui = FindAnyObjectByType<UIFase>();
    }

    void OnDestroy()
    {
        if (I == this) I = null;
        Chefe.Atual = null;
    }

    void Start()
    {
        Fluxo.FaseNoMapa = numero;
        if (kat != null)
        {
            kat.limiteEsquerdo = limites.xMin + 0.4f;
            kat.limiteDireito = limites.xMax - 0.4f;
            kat.alturaMorte = alturaMorte;
            checkpoint = kat.transform.position;
        }
        foreach (var c in FindObjectsByType<Coletavel>(FindObjectsSortMode.None))
            if (c.tipo == Coletavel.Tipo.Estrela) EstrelasNaFase++;

        if (cam != null) cam.Configurar(kat != null ? kat.transform : null, limites, vertical);
        if (ui != null) ui.MostrarTitulo(numero == 6 ? "Chefe final: Barão Gravatão" : "Fase " + numero + " · " + nome);
        IrPara(Estado.Jogando);
        LiberarControleEm(0.3f);
        if (aoComecar != null) aoComecar.Executar();
    }

    void IrPara(Estado e)
    {
        estado = e;
        EstadoDesde = Time.unscaledTime;
        if (ui != null)
        {
            ui.MostrarPausa(e == Estado.Pausa);
            ui.MostrarSoneca(e == Estado.Soneca);
            ui.MostrarResultado(e == Estado.Resultado);
        }
    }

    /// <summary>Celular: ligação, notificação ou troca de aplicativo pausa a fase.</summary>
    void OnApplicationPause(bool saiu)
    {
        if (saiu && Application.isMobilePlatform) Pausar();
    }

    void Update()
    {
        Efeitos.AtualizarHitStop();

        bool pausar = estado == Estado.Pausa || estado == Estado.Resultado || (estado == Estado.Jogando && Dialogo.Aberto);
        if (pausar) Time.timeScale = 0f;
        else if (Time.timeScale == 0f) Time.timeScale = 1f;

        float t = Time.unscaledTime - EstadoDesde;
        switch (estado)
        {
            case Estado.Jogando:
                if (!Dialogo.Aberto && Entrada.PausaApertou) Pausar();
                break;
            case Estado.Pausa:
                if (Entrada.PausaApertou && t > 0.2f && (ui == null || !ui.OpcoesAbertas) && PainelOpcoes.FechouNoQuadro != Time.frameCount) Retomar();
                break;
            case Estado.Soneca:
                if (t > 2.5f || (t > 0.6f && (Entrada.PularApertou || Entrada.Confirmar || Entrada.TocouNaTela))) AcordarDaSoneca();
                break;
            case Estado.Resultado:
                if (t > 1.8f && (Entrada.Confirmar || Entrada.PularApertou)) Continuar();
                break;
        }
    }

    // ------------------------------------------------------------------ botões da UI

    public void Pausar()
    {
        if (estado != Estado.Jogando || Dialogo.Aberto) return;
        Som.Tocar("menu");
        IrPara(Estado.Pausa);
    }

    public void Retomar()
    {
        if (estado != Estado.Pausa) return;
        IrPara(Estado.Jogando);
        LiberarControleEm(0.15f);
    }

    public void VoltarAoMapa() => Fluxo.Carregar(Fluxo.Mapa);

    /// <summary>Tela de resultado: segue para o mapa, com a próxima fase escolhida.</summary>
    public void Continuar()
    {
        if (estado != Estado.Resultado || Time.unscaledTime - EstadoDesde < 1f || saindo) return;
        saindo = true;
        Som.Tocar("confirma");
        Fluxo.FaseNoMapa = Mathf.Min(numero + 1, Progresso.TotalFases);
        Fluxo.Carregar(Fluxo.Mapa);
    }

    // ------------------------------------------------------------------ chamado pela Kat, itens e roteiros

    public void GanharEstrelas(int n)
    {
        Estrelas += n;
        EstrelaEm = Time.unscaledTime;
        estrelasParaCoracao += n;
        if (estrelasParaCoracao >= 100 && kat != null)
        {
            estrelasParaCoracao -= 100;
            kat.GanharCoracaoExtra();
            Efeitos.Texto(kat.transform.position + Vector3.up * 2.4f, "Coração extra!", Arte.Rosa, 50f, 1.5f);
            Som.Tocar("harpa");
        }
    }

    public void PegarLaco(int indice)
    {
        LacosNaFase |= 1 << indice;
        Progresso.GuardarLacos(numero, 1 << indice); // salva na hora: não pune quem tira soneca
    }

    public void SalvarCheckpoint(Vector3 pos) => checkpoint = pos;

    public void KatDormiu() => StartCoroutine(Soneca());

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
        if (kat != null) kat.Reviver(checkpoint);
        if (Chefe.Atual != null) Chefe.Atual.Reiniciar();
        IrPara(Estado.Jogando);
        LiberarControleEm(0.3f);
    }

    public void TravarArena(float xMin, float xMax, Vector3 posCamera)
    {
        if (kat != null) { kat.limiteEsquerdo = xMin; kat.limiteDireito = xMax; }
        if (cam != null) cam.Fixar(posCamera);
        // a arena vira o checkpoint
        checkpoint = new Vector3(Mathf.Clamp(kat != null ? kat.transform.position.x : xMin + 1f, xMin + 0.5f, xMax - 0.5f),
            kat != null ? kat.transform.position.y : 0f, 0f);
    }

    public void ComecarChefe(Chefe c)
    {
        Chefe.Atual = c;
        c.Comecar();
        Som.Tocar("ei", 0.7f);
    }

    public void TerminarChefe() => Projetil.LimparTodos();

    public void FimDeFase()
    {
        if (estado != Estado.Jogando) return;
        IrPara(Estado.Comemorando);
        kat?.Comemorar();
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
            if (kat != null && Random.value < 0.25f)
                Efeitos.Coracoes(kat.transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(1f, 3f), 0f), 1, 3f);
            yield return null;
        }
        Progresso.Concluir(numero);
        Som.Tema(0.7f);
        IrPara(Estado.Resultado);
    }

    /// <summary>Barão vencido: comemoração e epílogo (que leva aos créditos).</summary>
    public void FimDoJogo()
    {
        Progresso.Concluir(6);
        StartCoroutine(FimDoJogoRotina());
    }

    IEnumerator FimDoJogoRotina()
    {
        IrPara(Estado.Comemorando);
        kat?.Comemorar();
        yield return new WaitForSeconds(2f);
        Fluxo.FaseNoMapa = 6;
        Fluxo.Carregar(Fluxo.Epilogo);
    }
}
