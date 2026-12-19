using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tudo o que o jogo precisa carregar em tempo de execução: animações da Kat, quadros soltos
/// das cartelas, arte provisória, música e fonte. Criado e preenchido pelo menu
/// "Kitty Kat > Montar Jogo Completo" em Assets/Resources/KatArt.asset.
/// </summary>
public class KatArt : ScriptableObject
{
    public RuntimeAnimatorController katController;

    [Header("Quadros das cartelas da Kat")]
    public Sprite[] idle;
    public Sprite[] andar;
    public Sprite[] amor;
    public Sprite[] impacto;
    public Sprite[] queda;
    public Sprite[] soco;
    public Sprite[] chute;

    [Header("Arte do cenário (já existente)")]
    public Sprite estrela;
    public Sprite coracao;
    public Sprite grudinho;

    [Header("Arte provisória (Assets/Sprites/Provisorio)")]
    public List<Sprite> pecas = new List<Sprite>();

    [Header("Áudio")]
    [Tooltip("Música-tema. Toca no título, mapa, cenas e créditos.")]
    public AudioClip tema;
    [Tooltip("Opcional: música de cada fase (1 a 6). Vazio = usa a música-tema.")]
    public AudioClip[] musicaDaFase = new AudioClip[6];

    public Font fonte;
}
