using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Esta función la van a usar tus botones para guardar el personaje
    public void SeleccionarPersonaje(int personajeIndex)
    {
        // Guarda el número del personaje en la memoria del juego
        PlayerPrefs.SetInt("PersonajeElegido", personajeIndex);
        
        // Carga tu escena de juego
        //  (Asegúrate de que se llame así)
    }
}