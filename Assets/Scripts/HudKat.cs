using UnityEngine;

/// <summary>HUD simples: vida e estrelas no canto, e aviso de fim de jogo.</summary>
public class HudKat : MonoBehaviour
{
    KatController kat;
    GUIStyle estilo, estiloGrande;

    void Start()
    {
        kat = FindAnyObjectByType<KatController>();
    }

    void OnGUI()
    {
        if (kat == null) return;

        if (estilo == null)
        {
            estilo = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
            estilo.normal.textColor = new Color(0.55f, 0.15f, 0.4f);
            estiloGrande = new GUIStyle(estilo) { fontSize = 44, alignment = TextAnchor.MiddleCenter };
        }

        GUI.Label(new Rect(20, 15, 400, 40), "Vida: " + kat.Vida + " / " + kat.vidaMaxima, estilo);
        GUI.Label(new Rect(20, 55, 400, 40), "Estrelas: " + kat.Estrelas, estilo);

        if (kat.Morta)
            GUI.Label(new Rect(0, Screen.height * 0.3f, Screen.width, 80), "Fim de jogo! Aperte R para recomeçar", estiloGrande);
    }
}
