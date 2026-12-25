using UnityEngine;

public class Camara : MonoBehaviour
{
    // Con dos jugadores la vista se abre hasta este limite (mas alla se acaba el fondo)
    [SerializeField] private float ZoomMaximo = 1.25f;
    [SerializeField] private float Margen = 0.3f;
    [SerializeField] private float Suavizado = 0.15f;

    // Distancia horizontal maxima entre jugadores para que ambos quepan en pantalla
    public static float SeparacionMaxima { get; private set; } = Mathf.Infinity;

    private Camera Vista;
    private float ZoomInicial;
    private Vector3 VelocidadCamara;
    private float VelocidadZoom;

    void Awake()
    {
        Vista = GetComponent<Camera>();
        ZoomInicial = Vista.orthographicSize;
        ActualizarLimite();
    }

    void OnDestroy()
    {
        SeparacionMaxima = Mathf.Infinity;
    }

    void Update()
    {
        ActualizarLimite();

        // En pausa no hay nada que seguir (y SmoothDamp falla con tiempo 0)
        if (Time.deltaTime <= 0f) return;

        int vivos = 0;
        Vector2 minimo = Vector2.positiveInfinity;
        Vector2 maximo = Vector2.negativeInfinity;

        foreach (RobotMove jugador in RobotMove.Jugadores)
        {
            if (jugador.dead) continue;

            vivos++;
            minimo = Vector2.Min(minimo, jugador.transform.position);
            maximo = Vector2.Max(maximo, jugador.transform.position);
        }

        if (vivos == 0) return;

        Vector3 destino = (minimo + maximo) / 2f;
        destino.z = transform.position.z;

        // En solitario la camara va pegada al jugador
        if (!ModoJuego.DosJugadores)
        {
            transform.position = destino;
            return;
        }

        Vector2 separacion = maximo - minimo;
        float zoom = Mathf.Max(separacion.y / 2f + Margen, (separacion.x / 2f + Margen) / Vista.aspect);
        zoom = Mathf.Clamp(zoom, ZoomInicial, Mathf.Max(ZoomInicial, ZoomMaximo));

        transform.position = Vector3.SmoothDamp(transform.position, destino, ref VelocidadCamara, Suavizado);
        Vista.orthographicSize = Mathf.SmoothDamp(Vista.orthographicSize, zoom, ref VelocidadZoom, Suavizado);
    }

    private void ActualizarLimite()
    {
        SeparacionMaxima = 2f * (Mathf.Max(ZoomInicial, ZoomMaximo) * Vista.aspect - Margen);
    }
}
