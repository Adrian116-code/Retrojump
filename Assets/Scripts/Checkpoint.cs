using UnityEngine;
using UnityEngine.SceneManagement;

// Bandera: al tocarla, reiniciar el nivel empieza desde aqui. Volver al menu la olvida
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Mástil sin bandera, para cuando aún no se ha tocado.")]
    [SerializeField] private Sprite SinBandera;

    private static string EscenaGuardada;
    private static Vector3 PosicionGuardada;

    private Animator Bandera;
    private bool Activado;

    void Awake()
    {
        Bandera = GetComponent<Animator>();

        // Tras reiniciar, la bandera ya tocada sigue izada
        Activado = Buscar(out Vector3 guardada) && guardada == transform.position;
        Bandera.enabled = Activado;
        if (!Activado) GetComponent<SpriteRenderer>().sprite = SinBandera;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (Activado || !collision.CompareTag("Player")) return;

        Activado = true;
        Bandera.enabled = true;
        EscenaGuardada = SceneManager.GetActiveScene().name;
        PosicionGuardada = transform.position;
    }

    // Punto de salida guardado para la escena actual, si lo hay
    public static bool Buscar(out Vector3 posicion)
    {
        posicion = PosicionGuardada;
        return EscenaGuardada == SceneManager.GetActiveScene().name;
    }

    // Tambien al darle a Play, por si el editor no recarga los datos estaticos
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Olvidar()
    {
        EscenaGuardada = null;
    }
}
