using UnityEngine;

// Modo elegido en el menu; se conserva entre escenas y partidas
public static class ModoJuego
{
    private const string Clave = "DosJugadores";

    public static bool DosJugadores
    {
        get { return PlayerPrefs.GetInt(Clave, 0) == 1; }
        set { PlayerPrefs.SetInt(Clave, value ? 1 : 0); }
    }

    // Skin de quien aun no ha elegido: el robot azul original
    private const int SkinInicial = 1;

    // jugador: 1 o 2
    public static int LeerSkin(int jugador)
    {
        return PlayerPrefs.GetInt(ClaveSkin(jugador), SkinInicial);
    }

    public static void GuardarSkin(int jugador, int skin)
    {
        PlayerPrefs.SetInt(ClaveSkin(jugador), skin);
    }

    public static bool UsaMando(int jugador)
    {
        return PlayerPrefs.GetInt(ClaveMando(jugador), 0) == 1;
    }

    public static void GuardarUsaMando(int jugador, bool usaMando)
    {
        PlayerPrefs.SetInt(ClaveMando(jugador), usaMando ? 1 : 0);
        if (!usaMando) Mandos.Soltar(jugador);
    }

    // Control con el que empieza la partida cada jugador
    public static EsquemaControl ControlDe(int jugador)
    {
        return UsaMando(jugador) ? EsquemaControl.Mando : ControlesJugador.TecladoDe(jugador);
    }

    private static string ClaveMando(int jugador)
    {
        return "UsaMando" + jugador;
    }

    private static string ClaveSkin(int jugador)
    {
        return jugador == 2 ? "PersonajeElegido2" : "PersonajeElegido";
    }
}
