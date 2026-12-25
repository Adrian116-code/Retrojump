using UnityEngine;

// Boton del menu principal: aparta los botones hacia abajo y sube su panel
[RequireComponent(typeof(Collider2D))]
public class ScriptClickManager : MonoBehaviour
{
    [Header("Referencias de Objetos")]
    [Tooltip("Objeto padre de los botones del menú principal.")]
    [SerializeField] private GameObject grupoSuperior;

    [Tooltip("Panel que abre este botón.")]
    [SerializeField] private GameObject cuadroTexto;

    [Header("Configuración de Animación")]
    [SerializeField] private float velocidadAnimacion = 0.5f; // Segundos que tarda la animación
    [SerializeField] private float distanciaMovimientoVertical = 10f; // Qué tanto bajan/suben

    private Vector3 posOriginalGrupoSuperior;
    private Vector3 posOriginalCuadro;

    void Start()
    {
        posOriginalGrupoSuperior = grupoSuperior.transform.localPosition;
        posOriginalCuadro = cuadroTexto.transform.localPosition;
    }

    private void OnMouseDown()
    {
        Abrir();
    }

    public void Abrir()
    {
        Vector3 distancia = Vector3.up * distanciaMovimientoVertical;

        AnimacionMenu.Mover(this, velocidadAnimacion,
            new[] { grupoSuperior.transform, cuadroTexto.transform },
            new[] { posOriginalGrupoSuperior - distancia, posOriginalCuadro + distancia });
    }
}
