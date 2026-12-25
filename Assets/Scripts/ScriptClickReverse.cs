using UnityEngine;

// Boton "Regresar": devuelve los botones y el panel a su posicion inicial
[RequireComponent(typeof(Collider2D))]
public class ScriptClickReverse : MonoBehaviour
{
    [Header("Referencias de Objetos")]
    [Tooltip("Objeto padre de los botones del menú principal.")]
    [SerializeField] private GameObject grupoSuperior;

    [Tooltip("Panel que cierra este botón.")]
    [SerializeField] private GameObject cuadroTexto;

    [Header("Configuración de Animación")]
    [SerializeField] private float velocidadAnimacion = 0.5f; // Segundos que tarda la animación

    private Vector3 posOriginalGrupoSuperior;
    private Vector3 posOriginalCuadro;

    void Start()
    {
        posOriginalGrupoSuperior = grupoSuperior.transform.localPosition;
        posOriginalCuadro = cuadroTexto.transform.localPosition;
    }

    private void OnMouseDown()
    {
        Regresar();
    }

    public void Regresar()
    {
        AnimacionMenu.Mover(this, velocidadAnimacion,
            new[] { grupoSuperior.transform, cuadroTexto.transform },
            new[] { posOriginalGrupoSuperior, posOriginalCuadro });
    }
}
