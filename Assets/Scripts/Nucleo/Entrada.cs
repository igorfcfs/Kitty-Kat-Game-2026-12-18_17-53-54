using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controles do roteiro (seção 8.1). Teclado e controle ao mesmo tempo.
/// Andar: A/D ou setas · Pular: Espaço/W/seta cima · Soco: J/Z · Chute: K/X · Pausa: Esc/P
/// Controle: analógico/direcional · Sul = pular · Oeste = soco · Leste = chute · Start = pausa
/// </summary>
public static class Entrada
{
    static Keyboard K => Keyboard.current;
    static Gamepad G => Gamepad.current;

    public static float Horizontal
    {
        get
        {
            float x = 0f;
            if (K != null)
            {
                if (K.aKey.isPressed || K.leftArrowKey.isPressed) x -= 1f;
                if (K.dKey.isPressed || K.rightArrowKey.isPressed) x += 1f;
            }
            if (G != null)
            {
                float s = G.leftStick.x.ReadValue() + G.dpad.x.ReadValue();
                if (Mathf.Abs(s) > 0.3f) x = Mathf.Sign(s);
            }
            return x;
        }
    }

    public static bool BaixoSegurado =>
        (K != null && (K.sKey.isPressed || K.downArrowKey.isPressed)) ||
        (G != null && (G.leftStick.y.ReadValue() < -0.5f || G.dpad.down.isPressed));

    public static bool PularApertou =>
        (K != null && (K.spaceKey.wasPressedThisFrame || K.wKey.wasPressedThisFrame || K.upArrowKey.wasPressedThisFrame)) ||
        (G != null && G.buttonSouth.wasPressedThisFrame);

    public static bool PularSegurado =>
        (K != null && (K.spaceKey.isPressed || K.wKey.isPressed || K.upArrowKey.isPressed)) ||
        (G != null && G.buttonSouth.isPressed);

    public static bool SocoApertou =>
        (K != null && (K.jKey.wasPressedThisFrame || K.zKey.wasPressedThisFrame)) ||
        (G != null && G.buttonWest.wasPressedThisFrame);

    public static bool ChuteApertou =>
        (K != null && (K.kKey.wasPressedThisFrame || K.xKey.wasPressedThisFrame)) ||
        (G != null && G.buttonEast.wasPressedThisFrame);

    public static bool PausaApertou =>
        (K != null && (K.escapeKey.wasPressedThisFrame || K.pKey.wasPressedThisFrame)) ||
        (G != null && G.startButton.wasPressedThisFrame);

    // ---- menus
    public static bool Confirmar =>
        (K != null && (K.enterKey.wasPressedThisFrame || K.spaceKey.wasPressedThisFrame || K.numpadEnterKey.wasPressedThisFrame || K.jKey.wasPressedThisFrame)) ||
        (G != null && G.buttonSouth.wasPressedThisFrame);

    public static bool Voltar =>
        (K != null && (K.escapeKey.wasPressedThisFrame || K.backspaceKey.wasPressedThisFrame)) ||
        (G != null && (G.buttonEast.wasPressedThisFrame || G.startButton.wasPressedThisFrame));

    public static bool Cima =>
        (K != null && (K.wKey.wasPressedThisFrame || K.upArrowKey.wasPressedThisFrame)) ||
        (G != null && G.dpad.up.wasPressedThisFrame) || Stick(1, ref ultimoY);

    public static bool Baixo =>
        (K != null && (K.sKey.wasPressedThisFrame || K.downArrowKey.wasPressedThisFrame)) ||
        (G != null && G.dpad.down.wasPressedThisFrame) || Stick(-1, ref ultimoY2);

    public static bool Esquerda =>
        (K != null && (K.aKey.wasPressedThisFrame || K.leftArrowKey.wasPressedThisFrame)) ||
        (G != null && G.dpad.left.wasPressedThisFrame) || StickX(-1, ref ultimoX);

    public static bool Direita =>
        (K != null && (K.dKey.wasPressedThisFrame || K.rightArrowKey.wasPressedThisFrame)) ||
        (G != null && G.dpad.right.wasPressedThisFrame) || StickX(1, ref ultimoX2);

    static int ultimoY, ultimoY2, ultimoX, ultimoX2;

    // Analógico conta como "apertar" uma vez a cada vez que é inclinado.
    static bool Stick(int dir, ref int estado)
    {
        if (G == null) return false;
        float v = G.leftStick.y.ReadValue();
        int agora = v > 0.6f ? 1 : v < -0.6f ? -1 : 0;
        bool r = agora == dir && estado != dir;
        estado = agora;
        return r;
    }

    static bool StickX(int dir, ref int estado)
    {
        if (G == null) return false;
        float v = G.leftStick.x.ReadValue();
        int agora = v > 0.6f ? 1 : v < -0.6f ? -1 : 0;
        bool r = agora == dir && estado != dir;
        estado = agora;
        return r;
    }

    public static bool QualquerTecla =>
        (K != null && K.anyKey.wasPressedThisFrame) ||
        (G != null && (G.buttonSouth.wasPressedThisFrame || G.startButton.wasPressedThisFrame));
}
