using UnityEngine;

// Pone las skins y controles elegidos y anade al segundo jugador y su barra de vida cuando se juega en modo 2 jugadores
public class GestorJugadores : MonoBehaviour
{
    [SerializeField] private RobotMove JugadorPrefab;
    [SerializeField] private RobotMove Jugador1;
    [SerializeField] private VidaBarra BarraJugador1;
    [SerializeField] private AvisoMando AvisoPrefab;

    [SerializeField] private Vector3 SeparacionInicial = new Vector3(0.25f, 0f, 0f);
    [SerializeField] private Color ColorJugador2 = new Color(0.5f, 1f, 0.45f);

    void Awake()
    {
        Instantiate(AvisoPrefab);
        SalirDelCheckpoint();
        Jugador1.Control = ModoJuego.ControlDe(1);

        int skin1 = ModoJuego.LeerSkin(1);
        Jugador1.GetComponent<SkinJugador>().Aplicar(skin1);

        if (!ModoJuego.DosJugadores) return;

        // En la bandera salen juntos: puede estar en una plataforma pequena
        Vector3 separacion = Checkpoint.Buscar(out _) ? Vector3.zero : SeparacionInicial;

        RobotMove jugador2 = Instantiate(JugadorPrefab, Jugador1.transform.position + separacion, Quaternion.identity);
        jugador2.name = "ROBOT 2";
        jugador2.Numero = 2;
        jugador2.Control = ModoJuego.ControlDe(2);

        int skin2 = ModoJuego.LeerSkin(2);
        SkinJugador aspecto = jugador2.GetComponent<SkinJugador>();
        aspecto.Aplicar(skin2);

        // Con la misma skin, el color distingue al segundo jugador
        if (aspecto.SonIguales(skin1, skin2)) jugador2.GetComponent<SpriteRenderer>().color = ColorJugador2;

        // Los jugadores se atraviesan para no empujarse ni taponarse
        Physics2D.IgnoreCollision(Jugador1.GetComponent<Collider2D>(), jugador2.GetComponent<Collider2D>());

        CrearBarra(jugador2);
    }

    // Si ya se toco la bandera, la partida empieza en ella
    private void SalirDelCheckpoint()
    {
        if (!Checkpoint.Buscar(out Vector3 salida)) return;

        Jugador1.transform.position = salida;

        // La camara empieza ya alli, sin recorrer el nivel
        Transform camara = Camera.main.transform;
        camara.position = new Vector3(salida.x, salida.y, camara.position.z);
    }

    // Copia la barra del jugador 1 en la esquina superior derecha
    private void CrearBarra(RobotMove jugador2)
    {
        VidaBarra barra = Instantiate(BarraJugador1, BarraJugador1.transform.parent);
        barra.name = "Bg 2";
        barra.Jugador = jugador2;
        barra.transform.SetSiblingIndex(BarraJugador1.transform.GetSiblingIndex());

        RectTransform rect = (RectTransform)barra.transform;
        Vector2 posicion = rect.anchoredPosition;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(-posicion.x, posicion.y);
    }
}
