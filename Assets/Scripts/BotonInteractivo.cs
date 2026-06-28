using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class BotonInteractivo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [Header("Configuración de Escala")]
    [SerializeField] private float escalaMax = 1.15f; // Qué tan grande se pone (115%)
    [SerializeField] private float velocidad = 0.1f;   // Tiempo que tarda en agrandarse

    private Vector3 escalaOriginal;
    private Coroutine rutinaEscala;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Guardamos la escala inicial del botón
        escalaOriginal = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        CambiarEscala(escalaOriginal * escalaMax);
    }

    // Se ejecuta automáticamente cuando el mouse sale del Collider 2D
    public void OnPointerExit(PointerEventData eventData)
    {
        CambiarEscala(escalaOriginal);
    }

    private void CambiarEscala(Vector3 escalaObjetivo)
    {
        if (rutinaEscala != null)
        {
            StopCoroutine(rutinaEscala);
        }
        rutinaEscala = StartCoroutine(AnimarEscala(escalaObjetivo));
    }

    private IEnumerator AnimarEscala(Vector3 objetivo)
    {
        float tiempo = 0;
        Vector3 inicio = transform.localScale;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / velocidad;
            transform.localScale = Vector3.Lerp(inicio, objetivo, tiempo);
            yield return null;
        }

        transform.localScale = objetivo;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
