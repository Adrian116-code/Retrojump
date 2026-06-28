using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    // Cambiamos temporalmente a public para obligar a Unity a mostrarlos
    public GameObject[] personajesPrefabs; 
    public Transform puntoSpawn;

    void Start()
    {
        // Lee el número guardado (por defecto usa el 0)
        int index = PlayerPrefs.GetInt("PersonajeElegido", 0);

        // Verifica que el número esté dentro del rango
        if (personajesPrefabs != null && index >= 0 && index < personajesPrefabs.Length)
        {
            if (puntoSpawn != null)
            {
                Instantiate(personajesPrefabs[index], puntoSpawn.position, Quaternion.identity);
            }
            else
            {
                Debug.LogError("No has asignado el Punto de Spawn en el Inspector.");
            }
        }
        else
        {
            Debug.LogError("El índice de personaje no existe en la lista o la lista está vacía.");
        }
    }
}