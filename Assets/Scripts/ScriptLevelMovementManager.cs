using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))] // Asegura que haya un collider
public class ScriptLevelMovementManager : MonoBehaviour
{
    [Header("Referencias de Objetos")]
    [Tooltip("Arrastra aquí el objeto padre que contiene las 3 imágenes superiores (GrupoMenuSuperior).")]
    [SerializeField] private GameObject grupoSuperior;
    
    [Tooltip("Arrastra aquí el cuadro de texto café (CuadroTextoFondo).")]
    [SerializeField] private GameObject cuadroTexto;

    [Header("Configuración de Animación")]
    [SerializeField] private float velocidadAnimacion = 0.5f; // Segundos que tarda la animación
    [SerializeField] private float distanciaMovimientoHorizontal = 10f; // Qué tanto se mueven en el eje X

    private Vector3 posOriginalGrupoSuperior;
    private Vector3 posOriginalCuadro;
    private bool menuInvertido = false;
    private Coroutine corrutinaAnimacion;

    void Start()
    {
        // Guardar las posiciones originales al inicio
        if (grupoSuperior != null) posOriginalGrupoSuperior = grupoSuperior.transform.position;
        if (cuadroTexto != null) posOriginalCuadro = cuadroTexto.transform.position;
    }

    private void OnMouseDown()
    {
        InvertirMenu();
    }

    public void InvertirMenu()
    {
        if (grupoSuperior == null || cuadroTexto == null)
        {
            Debug.LogError("Faltan referencias de objetos en el script ScriptClickManager.");
            return;
        }

        // Detener la animación si ya se estaba ejecutando
        if (corrutinaAnimacion != null) StopCoroutine(corrutinaAnimacion);

        if (!menuInvertido)
        {
            // Forzamos a que mantengan exactamente su Y actual (o el original) para evitar cualquier desvío
            Vector3 destinoGrupo = new Vector3(posOriginalGrupoSuperior.x + distanciaMovimientoHorizontal, grupoSuperior.transform.position.y, posOriginalGrupoSuperior.z);
            Vector3 destinoCuadro = new Vector3(posOriginalCuadro.x - distanciaMovimientoHorizontal, cuadroTexto.transform.position.y, posOriginalCuadro.z);
            
            corrutinaAnimacion = StartCoroutine(AnimarMovimiento(destinoGrupo, destinoCuadro));
        }
        else
        {
            // Al regresar, aseguramos también que regresen al Y original exacto por seguridad
            Vector3 destinoGrupoOriginal = new Vector3(posOriginalGrupoSuperior.x, grupoSuperior.transform.position.y, posOriginalGrupoSuperior.z);
            Vector3 destinoCuadroOriginal = new Vector3(posOriginalCuadro.x, cuadroTexto.transform.position.y, posOriginalCuadro.z);

            corrutinaAnimacion = StartCoroutine(AnimarMovimiento(destinoGrupoOriginal, destinoCuadroOriginal));
        }

        menuInvertido = !menuInvertido;
    }

    private IEnumerator AnimarMovimiento(Vector3 destGrupo, Vector3 destCuadro)
    {
        float tiempo = 0;
        Vector3 inicioGrupo = grupoSuperior.transform.position;
        Vector3 inicioCuadro = cuadroTexto.transform.position;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / velocidadAnimacion;
            
            // Lerp moverá los objetos suavemente, pero como el inicio.y y el destino.y son iguales, Y no cambiará en absoluto
            grupoSuperior.transform.position = Vector3.Lerp(inicioGrupo, destGrupo, tiempo);
            cuadroTexto.transform.position = Vector3.Lerp(inicioCuadro, destCuadro, tiempo);
            
            yield return null;
        }

        // Asegurar posición final exacta
        grupoSuperior.transform.position = destGrupo;
        cuadroTexto.transform.position = destCuadro;
    }
}