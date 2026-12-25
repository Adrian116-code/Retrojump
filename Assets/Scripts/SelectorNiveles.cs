using UnityEngine;

// Carrusel de niveles: es el unico que decide donde va cada panel segun el nivel que se muestra
public class SelectorNiveles : MonoBehaviour
{
    [SerializeField] private Transform[] niveles;

    [Tooltip("Cuánto hay que mover en X cada nivel para que quede centrado.")]
    [SerializeField] private float[] desplazamientos;

    [Tooltip("Distancia extra para que los niveles vecinos no asomen por los lados.")]
    [SerializeField] private float separacion = 15f;

    [SerializeField] private float velocidadAnimacion = 0.5f; // Segundos que tarda la animación

    private Vector3[] originales;

    void Start()
    {
        originales = new Vector3[niveles.Length];
        for (int i = 0; i < niveles.Length; i++) originales[i] = niveles[i].localPosition;

        Vector3[] destinos = Destinos(0);
        for (int i = 0; i < niveles.Length; i++) niveles[i].localPosition = destinos[i];
    }

    public void Mostrar(int nivel)
    {
        AnimacionMenu.Mover(this, velocidadAnimacion, niveles, Destinos(nivel));
    }

    // Los anteriores quedan a la izquierda y los siguientes a la derecha
    private Vector3[] Destinos(int nivel)
    {
        Vector3[] destinos = new Vector3[niveles.Length];
        for (int i = 0; i < niveles.Length; i++)
            destinos[i] = originales[i] + Vector3.right * (desplazamientos[nivel] + (i - nivel) * separacion);

        return destinos;
    }
}
