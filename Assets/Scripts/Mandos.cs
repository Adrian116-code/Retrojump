using UnityEngine.InputSystem;

// Reparte los mandos conectados: cada jugador conserva el suyo y nunca comparten uno
public static class Mandos
{
    private static readonly Gamepad[] Asignados = new Gamepad[2];

    // Mando del jugador (1 o 2), o null si no hay ninguno libre
    public static Gamepad Obtener(int jugador)
    {
        int propio = jugador - 1;
        Gamepad ajeno = EnUso(3 - jugador) ? Asignados[1 - propio] : null;
        Gamepad mando = Asignados[propio];

        // Si los dos tuvieran el mismo, se lo queda el jugador 1
        if (mando != null && mando.added && (mando != ajeno || jugador == 1)) return mando;

        foreach (Gamepad conectado in Gamepad.all)
        {
            if (conectado == ajeno) continue;

            Asignados[propio] = conectado;
            return conectado;
        }

        return null;
    }

    public static void Soltar(int jugador)
    {
        Asignados[jugador - 1] = null;
    }

    private static bool EnUso(int jugador)
    {
        return ModoJuego.UsaMando(jugador) && (jugador == 1 || ModoJuego.DosJugadores);
    }
}
