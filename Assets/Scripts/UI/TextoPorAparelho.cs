using UnityEngine;
using UnityEngine.UI;

/// <summary>Troca o texto quando se joga por toque (ex.: "Pular (Esc)" vira "Pular"). O texto normal é o do próprio Text.</summary>
[RequireComponent(typeof(Text))]
public class TextoPorAparelho : MonoBehaviour
{
    [Tooltip("Texto mostrado no celular. Vazio = nada.")]
    public string textoToque = "";

    Text texto;
    string normal;

    void Awake()
    {
        texto = GetComponent<Text>();
        normal = texto.text;
    }

    void Update()
    {
        string quero = Entrada.ModoToque ? textoToque : normal;
        if (texto.text != quero) texto.text = quero;
    }
}
