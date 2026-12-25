using TMPro;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [Header("Selector de skins")]
    [Tooltip("En el mismo orden que el numero que manda cada boton a SeleccionarPersonaje.")]
    [SerializeField] private Transform[] Personajes;
    [SerializeField] private TMP_Text TextoJugador;
    [SerializeField] private TMP_Text MarcaJugador1;
    [SerializeField] private TMP_Text MarcaJugador2;

    [Tooltip("Posicion de la marca respecto al personaje; en X se separan J1 y J2.")]
    [SerializeField] private Vector3 PosicionMarca = new Vector3(0.45f, 1.2f, -1f);

    [Header("Selector de control")]
    [SerializeField] private TMP_Text TextoControl;

    private int JugadorActual = 1;

    void Start()
    {
        // Cada partida nueva empieza desde el principio del nivel
        Checkpoint.Olvidar();
        Actualizar();
    }

    void Update()
    {
        // Se refresca siempre porque el mando puede conectarse con el menu abierto
        TextoControl.text = "CONTROL: " + NombreControl();
    }

    // Esta función la usan los botones de los personajes para guardar la skin
    public void SeleccionarPersonaje(int personajeIndex)
    {
        ModoJuego.GuardarSkin(JugadorActual, personajeIndex);
        Actualizar();
    }

    // Cambia el jugador que está eligiendo
    public void CambiarJugador()
    {
        JugadorActual = JugadorActual == 1 ? 2 : 1;
        Actualizar();
    }

    // Alterna entre teclado y mando para el jugador que está eligiendo
    public void CambiarControl()
    {
        ModoJuego.GuardarUsaMando(JugadorActual, !ModoJuego.UsaMando(JugadorActual));
    }

    private string NombreControl()
    {
        if (!ModoJuego.UsaMando(JugadorActual)) return JugadorActual == 1 ? "TECLADO (WASD)" : "TECLADO (IJKL)";
        return Mandos.Obtener(JugadorActual) != null ? "MANDO" : "MANDO (SIN CONECTAR)";
    }

    private void Actualizar()
    {
        TextoJugador.text = "ELIGE: JUGADOR " + JugadorActual;
        ColocarMarca(MarcaJugador1, ModoJuego.LeerSkin(1), -PosicionMarca.x);
        ColocarMarca(MarcaJugador2, ModoJuego.LeerSkin(2), PosicionMarca.x);
    }

    private void ColocarMarca(TMP_Text marca, int skin, float x)
    {
        Vector3 desplazamiento = new Vector3(x, PosicionMarca.y, PosicionMarca.z);
        marca.transform.position = Personajes[Mathf.Clamp(skin, 0, Personajes.Length - 1)].position + desplazamiento;
    }
}
