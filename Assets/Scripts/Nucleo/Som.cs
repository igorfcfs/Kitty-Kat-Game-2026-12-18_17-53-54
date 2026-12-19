using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Música (com slot da música-tema e slots opcionais por fase) e efeitos sonoros provisórios
/// gerados por código: curtos, agudos e "redondos", como pede o roteiro (seção 11.3).
/// </summary>
public class Som : MonoBehaviour
{
    public static Som I { get; private set; }

    public enum TipoMusica { Tema, DaFase, Silencio }

    [Tooltip("Música desta cena. Cada cena tem um objeto \"Som\"; o primeiro fica vivo entre as cenas e só troca a música.")]
    public TipoMusica musicaDaCena = TipoMusica.Tema;
    [Range(1, 6)] public int fase = 1;
    [Tooltip("Opcional: outra música só para esta cena.")]
    public AudioClip outraMusica;
    [Range(0f, 1f)] public float volume = 1f;

    AudioSource musica;
    readonly List<AudioSource> canais = new List<AudioSource>();
    int proximoCanal;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    AudioClip musicaAtual;
    float volumeAlvoMusica = 1f;
    float sequenciaPlim;
    int passoPlim;

    const int Taxa = 44100;

    void Awake()
    {
        if (I != null && I != this)
        {
            I.TocarMusicaDe(this);
            Destroy(gameObject);
            return;
        }
        I = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        musica = gameObject.AddComponent<AudioSource>();
        musica.loop = true;
        musica.playOnAwake = false;
        musica.ignoreListenerPause = true;
        for (int i = 0; i < 8; i++)
        {
            var c = gameObject.AddComponent<AudioSource>();
            c.playOnAwake = false;
            canais.Add(c);
        }
        GerarEfeitos();
    }

    void Start()
    {
        if (I == this) TocarMusicaDe(this);
    }

    void TocarMusicaDe(Som cena)
    {
        if (cena.outraMusica != null) Musica(cena.outraMusica, cena.volume);
        else if (cena.musicaDaCena == TipoMusica.Tema) Musica(Arte.Dados.tema, cena.volume);
        else if (cena.musicaDaCena == TipoMusica.DaFase) DaFase(cena.fase);
        else { musica.Stop(); musicaAtual = null; }
    }

    void Update()
    {
        float alvo = Progresso.VolumeMusica * volumeAlvoMusica;
        musica.volume = Mathf.MoveTowards(musica.volume, alvo, Time.unscaledDeltaTime * 1.5f);
    }

    // ------------------------------------------------------------------ música

    /// <summary>Toca a música-tema (título, mapa, cenas, créditos).</summary>
    public static void Tema(float volume = 1f) => I?.Musica(Arte.Dados.tema, volume);

    /// <summary>Música da fase (1 a 6). Se o slot estiver vazio, usa a música-tema mais baixa.</summary>
    public static void DaFase(int fase)
    {
        if (I == null) return;
        var lista = Arte.Dados.musicaDaFase;
        AudioClip c = lista != null && fase - 1 >= 0 && fase - 1 < lista.Length ? lista[fase - 1] : null;
        if (c != null) I.Musica(c, 1f);
        else I.Musica(Arte.Dados.tema, 0.55f);
    }

    void Musica(AudioClip clip, float volume)
    {
        volumeAlvoMusica = volume;
        if (clip == null)
        {
            if (musicaAtual == null)
                Debug.LogWarning("[Kitty Kat] Nenhuma música no slot. Arraste o arquivo para Assets/Audio e rode Kitty Kat > Montar Jogo Completo.");
            musica.Stop();
            musicaAtual = null;
            return;
        }
        if (clip == musicaAtual && musica.isPlaying) return;
        musicaAtual = clip;
        musica.clip = clip;
        musica.volume = 0f;
        musica.Play();
    }

    // ------------------------------------------------------------------ efeitos

    /// <summary>Toca um efeito: plim, boing, pa, forte, miau, sino, harpa, quebra, tsc, poof, vitoria, ei, fala, pulo, carimbo, whoosh, menu, confirma.</summary>
    public static void Tocar(string nome, float pitch = 1f, float volume = 1f)
    {
        if (I == null || !I.clips.TryGetValue(nome, out var clip)) return;
        var c = I.canais[I.proximoCanal];
        I.proximoCanal = (I.proximoCanal + 1) % I.canais.Count;
        c.pitch = pitch * Random.Range(0.95f, 1.05f); // variação de ±5% (seção 11.3)
        c.PlayOneShot(clip, volume * Progresso.VolumeEfeitos);
    }

    /// <summary>Estrelas em sequência sobem de tom.</summary>
    public static void Plim()
    {
        if (I == null) return;
        if (Time.unscaledTime - I.sequenciaPlim > 0.6f) I.passoPlim = 0;
        I.sequenciaPlim = Time.unscaledTime;
        Tocar("plim", Mathf.Pow(1.0595f, Mathf.Min(I.passoPlim, 12) * 1f), 0.7f);
        I.passoPlim++;
    }

    void GerarEfeitos()
    {
        clips["plim"] = Gerar("plim", 0.18f, (t, d) => (Seno(t, t < 0.06f ? 1320 : 1760) * 0.5f + Seno(t, 2640) * 0.15f) * Envelope(t, d, 0.005f));
        clips["boing"] = Gerar("boing", 0.28f, (t, d) => Seno(t, 180 + 520 * Mathf.Sqrt(t / d) + Mathf.Sin(t * 60) * 40) * Envelope(t, d, 0.01f) * 0.8f);
        clips["pulo"] = Gerar("pulo", 0.15f, (t, d) => Seno(t, 420 + 900 * t / d) * Envelope(t, d, 0.005f) * 0.45f);
        clips["pa"] = Gerar("pa", 0.12f, (t, d) => (Ruido() * 0.5f + Seno(t, 320 - 800 * t)) * Envelope(t, d, 0.002f) * 0.7f);
        clips["forte"] = Gerar("forte", 0.25f, (t, d) => (Ruido() * 0.4f + Seno(t, 220 - 300 * t) + Seno(t, 660) * 0.3f) * Envelope(t, d, 0.002f) * 0.8f);
        clips["miau"] = Gerar("miau", 0.32f, (t, d) => Triangular(t, 650 + 350 * Mathf.Sin(t / d * Mathf.PI) + Mathf.Sin(t * 40) * 20) * Envelope(t, d, 0.03f) * 0.5f);
        clips["sino"] = Gerar("sino", 0.9f, (t, d) => (Seno(t, 1047) + Seno(t, 1568) * 0.5f + Seno(t, 2093) * 0.25f) * Mathf.Exp(-t * 5f) * 0.45f);
        clips["harpa"] = Gerar("harpa", 0.9f, (t, d) => Arpejo(t, new[] { 523f, 659f, 784f, 1047f, 1319f }, 0.09f) * 0.45f);
        clips["vitoria"] = Gerar("vitoria", 1.2f, (t, d) => Arpejo(t, new[] { 523f, 659f, 784f, 1047f }, 0.14f) * 0.55f);
        clips["quebra"] = Gerar("quebra", 0.25f, (t, d) => Ruido() * Envelope(t, d, 0.002f) * 0.6f * (1f - t / d));
        clips["tsc"] = Gerar("tsc", 0.12f, (t, d) => Ruido() * Envelope(t, d, 0.002f) * 0.35f * Seno(t, 4000));
        clips["poof"] = Gerar("poof", 0.3f, (t, d) => Ruido() * Envelope(t, d, 0.02f) * 0.35f);
        clips["whoosh"] = Gerar("whoosh", 0.3f, (t, d) => Ruido() * Mathf.Sin(t / d * Mathf.PI) * 0.3f);
        clips["ei"] = Gerar("ei", 0.22f, (t, d) => Quadrada(t, t < 0.1f ? 392 : 523) * Envelope(t, d, 0.01f) * 0.25f);
        clips["fala"] = Gerar("fala", 0.06f, (t, d) => Triangular(t, 600) * Envelope(t, d, 0.005f) * 0.35f);
        clips["carimbo"] = Gerar("carimbo", 0.2f, (t, d) => (Ruido() * 0.6f + Seno(t, 90)) * Envelope(t, d, 0.001f) * 0.8f);
        clips["menu"] = Gerar("menu", 0.07f, (t, d) => Seno(t, 880) * Envelope(t, d, 0.003f) * 0.4f);
        clips["confirma"] = Gerar("confirma", 0.2f, (t, d) => Arpejo(t, new[] { 784f, 1175f }, 0.07f) * 0.5f);
        clips["zzz"] = Gerar("zzz", 1.0f, (t, d) => Triangular(t, 300 - 120 * t) * Mathf.Sin(t * Mathf.PI / d) * 0.25f);
    }

    delegate float Onda(float t, float duracao);

    AudioClip Gerar(string nome, float duracao, Onda onda)
    {
        int n = Mathf.CeilToInt(duracao * Taxa);
        var dados = new float[n];
        for (int i = 0; i < n; i++)
            dados[i] = Mathf.Clamp(onda(i / (float)Taxa, duracao), -1f, 1f);
        var clip = AudioClip.Create(nome, n, 1, Taxa, false);
        clip.SetData(dados, 0);
        return clip;
    }

    static float Seno(float t, float f) => Mathf.Sin(2f * Mathf.PI * f * t);
    static float Quadrada(float t, float f) => Mathf.Sign(Mathf.Sin(2f * Mathf.PI * f * t)) * 0.6f;
    static float Triangular(float t, float f) => Mathf.PingPong(t * f * 4f, 2f) - 1f;
    static float Ruido() => Random.value * 2f - 1f;

    static float Envelope(float t, float d, float ataque)
    {
        float a = Mathf.Clamp01(t / ataque);
        float r = Mathf.Clamp01((d - t) / (d * 0.6f));
        return a * r;
    }

    static float Arpejo(float t, float[] notas, float passo)
    {
        float s = 0f;
        for (int i = 0; i < notas.Length; i++)
        {
            float ti = t - i * passo;
            if (ti < 0f) continue;
            s += Seno(ti, notas[i]) * Mathf.Exp(-ti * 6f);
        }
        return s / 2f;
    }
}
