using UnityEngine;

// Flecha del panel de niveles
[RequireComponent(typeof(Collider2D))]
public class ScriptLevelMovementManager : MonoBehaviour
{
    [SerializeField] private SelectorNiveles selector;

    [Tooltip("Posición en la lista del selector del nivel que muestra esta flecha (0 = primero).")]
    [SerializeField] private int nivelDestino;

    private void OnMouseDown()
    {
        selector.Mostrar(nivelDestino);
    }
}
