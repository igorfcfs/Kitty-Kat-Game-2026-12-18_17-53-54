using System;
using UnityEngine;

/// <summary>
/// Cena em quadros (prólogo e epílogo do roteiro, seções 5.0 e 5.7). Cada quadro é um objeto filho do
/// Canvas (fundo e personagens); este script mostra um de cada vez, roda as falas e depois troca de cena.
/// </summary>
public class CenaQuadros : MonoBehaviour
{
    [Serializable]
    public class Quadro
    {
        public string nome;
        [Tooltip("O objeto do Canvas com o fundo e os personagens deste quadro.")]
        public CanvasGroup objeto;
        public Fala[] falas;
        [Tooltip("Sem falas: quantos segundos o quadro fica na tela.")]
        public float duracao = 3f;
        [Tooltip("Toca o som de vitória (quadro do logo).")]
        public bool fanfarra;
    }

    public Quadro[] quadros;
    [Tooltip("Cena carregada no fim.")]
    public string proximaCena = Fluxo.Mapa;
    [Tooltip("Marca o prólogo como visto (JOGAR vai direto para o mapa depois).")]
    public bool ehPrologo;

    int atual = -1;
    float desde;
    bool terminou;

    void Start()
    {
        Time.timeScale = 1f;
        foreach (var q in quadros) if (q.objeto != null) q.objeto.gameObject.SetActive(false);
        Proximo();
    }

    void Proximo()
    {
        if (terminou) return;
        if (atual >= 0 && atual < quadros.Length && quadros[atual].objeto != null) quadros[atual].objeto.gameObject.SetActive(false);
        atual++;
        desde = Time.unscaledTime;
        if (atual >= quadros.Length) { Terminar(); return; }
        var q = quadros[atual];
        if (q.objeto != null) { q.objeto.gameObject.SetActive(true); q.objeto.alpha = 0f; }
        if (q.fanfarra) Som.Tocar("vitoria");
        if (q.falas != null && q.falas.Length > 0) Dialogo.Mostrar(Proximo, q.falas);
    }

    void Update()
    {
        if (terminou || atual < 0 || atual >= quadros.Length) return;
        var q = quadros[atual];
        float t = Time.unscaledTime - desde;
        if (q.objeto != null) q.objeto.alpha = Mathf.Clamp01(t / 0.4f);
        if (Entrada.PausaApertou && t > 0.3f) { Pular(); return; }
        if ((q.falas == null || q.falas.Length == 0) && (t > q.duracao || (t > 0.5f && (Entrada.Confirmar || Entrada.TocouNaTela)))) Proximo();
    }

    /// <summary>Botão "Pular cena" (e tecla Esc).</summary>
    public void Pular()
    {
        Dialogo.Fechar();
        Terminar();
    }

    void Terminar()
    {
        if (terminou) return;
        terminou = true;
        string destino = proximaCena;
        if (ehPrologo)
        {
            Progresso.ViuPrologo = true;
            if (Fluxo.PrologoVoltaAoTitulo) destino = Fluxo.Titulo;
            Fluxo.PrologoVoltaAoTitulo = false;
        }
        Fluxo.Carregar(destino);
    }
}
