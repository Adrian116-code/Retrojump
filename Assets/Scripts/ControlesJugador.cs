using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// Los valores se guardan en las escenas: anadir los nuevos siempre al final
public enum EsquemaControl
{
    TecladoWASD,
    TecladoIJKL,
    Mando
}

// Unico sitio donde se decide que tecla o boton hace cada accion
public static class ControlesJugador
{
    // Cuanto hay que inclinar la palanca para que cuente
    private const float ZonaMuerta = 0.35f;

    // Teclado que le corresponde a cada jugador (1 o 2)
    public static EsquemaControl TecladoDe(int jugador)
    {
        return jugador == 2 ? EsquemaControl.TecladoIJKL : EsquemaControl.TecladoWASD;
    }

    // -1 izquierda, 0 quieto, 1 derecha
    public static float Horizontal(EsquemaControl esquema, int jugador)
    {
        if (esquema == EsquemaControl.Mando)
        {
            Gamepad mando = Mandos.Obtener(jugador);
            if (mando == null) return 0f;

            float palanca = mando.leftStick.x.ReadValue();
            return Sentido(
                palanca < -ZonaMuerta || mando.dpad.left.isPressed,
                palanca > ZonaMuerta || mando.dpad.right.isPressed);
        }

        Keyboard teclado = Keyboard.current;
        if (teclado == null) return 0f;

        if (esquema == EsquemaControl.TecladoIJKL)
            return Sentido(teclado.jKey.isPressed, teclado.lKey.isPressed);

        return Sentido(
            teclado.aKey.isPressed || teclado.leftArrowKey.isPressed,
            teclado.dKey.isPressed || teclado.rightArrowKey.isPressed);
    }

    public static bool SaltoPulsado(EsquemaControl esquema, int jugador)
    {
        if (esquema == EsquemaControl.Mando)
        {
            Gamepad mando = Mandos.Obtener(jugador);
            return mando != null && mando.buttonSouth.wasPressedThisFrame;
        }

        KeyControl tecla = esquema == EsquemaControl.TecladoIJKL ? Keyboard.current?.iKey : Keyboard.current?.wKey;
        return tecla != null && tecla.wasPressedThisFrame;
    }

    public static bool DisparoMantenido(EsquemaControl esquema, int jugador)
    {
        if (esquema == EsquemaControl.Mando)
        {
            Gamepad mando = Mandos.Obtener(jugador);
            return mando != null && (mando.buttonWest.isPressed || mando.rightTrigger.isPressed);
        }

        KeyControl tecla = esquema == EsquemaControl.TecladoIJKL ? Keyboard.current?.oKey : Keyboard.current?.spaceKey;
        return tecla != null && tecla.isPressed;
    }

    private static float Sentido(bool izquierda, bool derecha)
    {
        return (derecha ? 1f : 0f) - (izquierda ? 1f : 0f);
    }
}
