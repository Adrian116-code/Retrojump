using UnityEngine;
using UnityEngine.SceneManagement; // Súper importante para poder cambiar de escena

[RequireComponent(typeof(Collider2D))] // Asegura que tenga un collider para detectar el clic
public class CambiarEscena : MonoBehaviour
{
    [Header("Configuración de la Escena")]
    [Tooltip("SampleScene")]
    [SerializeField] private string nombreDeEscena;

    // Unity ejecuta esto automáticamente al hacer clic en la imagen (con Collider 2D)
    private void OnMouseDown()
    {
        if (!string.IsNullOrEmpty(nombreDeEscena))
        {
            SceneManager.LoadScene(nombreDeEscena);
        }
        else
        {
            Debug.LogError("¡Olvidaste escribir el nombre de la escena en el Inspector de la imagen de PLAY!");
        }
    }
}