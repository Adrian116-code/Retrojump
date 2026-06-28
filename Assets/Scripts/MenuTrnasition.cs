using UnityEngine;
using System.Collections;

public class MenuTransition : MonoBehaviour
{
    [Header("Referencias de Objetos")]
    [SerializeField] private GameObject contenedorBotones; // El objeto padre que tiene los 3 botones circulares
    [SerializeField] private GameObject cuadroTexto;        // Tu cuadro café con borde dorado

    [Header("Configuración de Posiciones")]
    // Coordenadas en el eje Y (puedes ajustarlas en el Inspector)
    [SerializeField] private float yBotonesOcultos = -10f; 
    [SerializeField] private float yCuadroVisible = 0f;    
    [SerializeField] private float velocidad = 0.5f;       // Tiempo en segundos que dura la animación

    private Vector3 posOriginalBotones;
    private Vector3 posOriginalCuadro;
    private bool menuCambiado = false;

    void Start()
    {
        // Guardamos las posiciones iniciales con las que arranca el juego
        if (contenedorBotones != null) posOriginalBotones = contenedorBotones.transform.position;
        if (cuadroTexto != null) posOriginalCuadro = cuadroTexto.transform.position;
    }

    // Esta función la llamaremos desde el botón del script
    public void IntercambiarMenu()
    {
        StopAllCoroutines(); // Detiene cualquier animación en curso por seguridad

        if (!menuCambiado)
        {
            // Definimos hacia dónde van
            Vector3 destinoBotones = new Vector3(posOriginalBotones.x, yBotonesOcultos, posOriginalBotones.z);
            Vector3 destinoCuadro = new Vector3(posOriginalCuadro.x, yCuadroVisible, posOriginalCuadro.z);
            
            StartCoroutine(AnimarMovimiento(destinoBotones, destinoCuadro));
        }
        else
        {
            // Si volvemos a presionar, regresan a su estado original
            StartCoroutine(AnimarMovimiento(posOriginalBotones, posOriginalCuadro));
        }

        menuCambiado = !menuCambiado;
    }

    private IEnumerator AnimarMovimiento(Vector3 destBotones, Vector3 destCuadro)
    {
        float tiempo = 0;
        Vector3 inicioBotones = contenedorBotones.transform.position;
        Vector3 inicioCuadro = cuadroTexto.transform.position;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / velocidad;
            
            // Movimiento suave con Lerp
            contenedorBotones.transform.position = Vector3.Lerp(inicioBotones, destBotones, tiempo);
            cuadroTexto.transform.position = Vector3.Lerp(inicioCuadro, destCuadro, tiempo);
            
            yield return null;
        }

        // Aseguramos la posición final exacta
        contenedorBotones.transform.position = destBotones;
        cuadroTexto.transform.position = destCuadro;
    }
}