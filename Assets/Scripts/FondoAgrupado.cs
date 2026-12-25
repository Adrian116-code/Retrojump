using System.Collections.Generic;
using UnityEngine;

// Fondo en bucle: los hijos son la imagen y su reflejo, que se alternan para que casen los bordes
public class NewMonoBehaviourScript : MonoBehaviour
{
    // Las piezas se pisan un poco para que no se vea una linea en la union
    private const float Solape = 0.02f;

    [SerializeField] private float velocidad = 2f;      // Velocidad de movimiento

    private readonly List<Transform> piezasFondo = new List<Transform>();
    private Camera vista;
    private float anchoPieza;
    private float desplazamiento;

    void Start()
    {
        vista = FindFirstObjectByType<Camera>();

        foreach (Transform hijo in transform) piezasFondo.Add(hijo);

        // Ancho real de la imagen en la escena
        anchoPieza = piezasFondo[0].GetComponent<SpriteRenderer>().bounds.size.x - Solape;

        // La primera pieza empieza donde esta colocada en la escena
        desplazamiento = piezasFondo[0].position.x;
        Colocar();
    }

    void Update()
    {
        desplazamiento += velocidad * Time.deltaTime;
        Colocar();
    }

    private void Colocar()
    {
        CompletarPiezas();

        float anchoTotal = anchoPieza * piezasFondo.Count;
        desplazamiento = Mathf.Repeat(desplazamiento, anchoTotal);

        for (int i = 0; i < piezasFondo.Count; i++)
        {
            Vector3 posicion = piezasFondo[i].position;
            posicion.x = Inicio() + Mathf.Repeat(desplazamiento + i * anchoPieza - Inicio(), anchoTotal);
            piezasFondo[i].position = posicion;
        }
    }

    // En pantallas muy anchas dos imagenes no bastan; se copian de dos en dos para mantener la alternancia
    private void CompletarPiezas()
    {
        while ((piezasFondo.Count - 1) * anchoPieza < MedioAncho() * 2f)
        {
            piezasFondo.Add(Instantiate(piezasFondo[0], transform));
            piezasFondo.Add(Instantiate(piezasFondo[1], transform));
        }
    }

    // Centro de una pieza que acaba de quedar fuera por la izquierda
    private float Inicio()
    {
        return vista.transform.position.x - MedioAncho() - anchoPieza / 2f;
    }

    private float MedioAncho()
    {
        return vista.orthographicSize * vista.aspect;
    }
}
