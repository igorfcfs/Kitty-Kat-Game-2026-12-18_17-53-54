using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controles do roteiro (seção 8.1). Teclado e controle ao mesmo tempo.
/// Andar: A/D ou setas · Pular: Espaço/W/seta cima · Soco: J/Z · Chute: K/X · Pausa: Esc/P
/// Celular: botões na tela (<see cref="ControlesToque"/>), que chamam Toque(...) aqui embaixo.
/// Controle: analógico/direcional · Sul = pular · Oeste = soco · Leste = chute · Start = pausa
/// </summary>
public static class Entrada
{
    static Keyboard K => Keyboard.current;
    static Gamepad G => Gamepad.current;
    static Touchscreen T => Touchscreen.current;

    // ------------------------------------------------------------------ toque (celular)

    static bool modoToque;
    static int modoVistoEm = -1;
    static float toqueX;
    static bool toqueBaixo, toquePular;
    static int pularEm = -1, socoEm = -1, chuteEm = -1;

    /// <summary>
    /// Mostrar os botões na tela? Vale o último aparelho usado: tocou, aparecem; usou teclado ou controle, somem.
    /// No celular já começa ligado.
    /// </summary>
    public static bool ModoToque
    {
        get
        {
            if (modoVistoEm == Time.frameCount) return modoToque;
            modoVistoEm = Time.frameCount;
            if (T != null && T.primaryTouch.press.wasPressedThisFrame) modoToque = true;
            // o botão Voltar do Android chega como Esc: não conta como teclado
            else if (K != null && K.anyKey.wasPressedThisFrame && !K.escapeKey.wasPressedThisFrame) modoToque = false;
            else if (G != null && (G.buttonSouth.wasPressedThisFrame || G.buttonWest.wasPressedThisFrame || G.buttonEast.wasPressedThisFrame ||
                                   G.startButton.wasPressedThisFrame || G.dpad.ReadValue().sqrMagnitude > 0.25f || G.leftStick.ReadValue().sqrMagnitude > 0.25f)) modoToque = false;
            return modoToque;
        }
    }

    /// <summary>Um dedo encostou em qualquer lugar da tela neste quadro (pular telas sem botão).</summary>
    public static bool TocouNaTela => T != null && T.primaryTouch.press.wasPressedThisFrame;

    /// <summary>Estado dos botões da tela, informado a cada quadro pelos <see cref="ControlesToque"/>.</summary>
    public static void Toque(float x, bool baixo, bool pular, bool apertouPular, bool apertouSoco, bool apertouChute)
    {
        toqueX = x;
        toqueBaixo = baixo;
        toquePular = pular;
        if (apertouPular) pularEm = Time.frameCount;
        if (apertouSoco) socoEm = Time.frameCount;
        if (apertouChute) chuteEm = Time.frameCount;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Zerar()
    {
        modoToque = Application.isMobilePlatform;
        modoVistoEm = pularEm = socoEm = chuteEm = -1;
        Toque(0f, false, false, false, false, false);
        // sem isto o celular roda os menus a 30 quadros por segundo
#if !UNITY_WEBGL || UNITY_EDITOR
        if (Application.isMobilePlatform) Application.targetFrameRate = 60;
#endif
    }

    // ------------------------------------------------------------------ jogo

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
            if (toqueX != 0f) x = toqueX;
            return x;
        }
    }

    public static bool BaixoSegurado => toqueBaixo ||
        (K != null && (K.sKey.isPressed || K.downArrowKey.isPressed)) ||
        (G != null && (G.leftStick.y.ReadValue() < -0.5f || G.dpad.down.isPressed));

    public static bool PularApertou => pularEm == Time.frameCount ||
        (K != null && (K.spaceKey.wasPressedThisFrame || K.wKey.wasPressedThisFrame || K.upArrowKey.wasPressedThisFrame)) ||
        (G != null && G.buttonSouth.wasPressedThisFrame);

    public static bool PularSegurado => toquePular ||
        (K != null && (K.spaceKey.isPressed || K.wKey.isPressed || K.upArrowKey.isPressed)) ||
        (G != null && G.buttonSouth.isPressed);

    public static bool SocoApertou => socoEm == Time.frameCount ||
        (K != null && (K.jKey.wasPressedThisFrame || K.zKey.wasPressedThisFrame)) ||
        (G != null && G.buttonWest.wasPressedThisFrame);

    public static bool ChuteApertou => chuteEm == Time.frameCount ||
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
