using System.Collections;
using UnityEngine;

// Mueve los paneles del menu. Solo hay una animacion a la vez, para que dos botones no se pisen
public static class AnimacionMenu
{
    // Si la escena cambia a mitad de animacion, Unity lo da por null y el menu queda libre
    private static MonoBehaviour EnCurso;

    // Lleva cada objeto a su destino (posicion local). No hace nada si ya hay otra animacion
    public static bool Mover(MonoBehaviour boton, float duracion, Transform[] objetos, Vector3[] destinos)
    {
        if (EnCurso != null) return false;

        EnCurso = boton;
        boton.StartCoroutine(Animar(duracion, objetos, destinos));
        return true;
    }

    private static IEnumerator Animar(float duracion, Transform[] objetos, Vector3[] destinos)
    {
        Vector3[] inicios = new Vector3[objetos.Length];
        for (int i = 0; i < objetos.Length; i++) inicios[i] = objetos[i].localPosition;

        float tiempo = 0f;
        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracion;
            for (int i = 0; i < objetos.Length; i++)
                objetos[i].localPosition = Vector3.Lerp(inicios[i], destinos[i], tiempo);

            yield return null;
        }

        EnCurso = null;
    }
}
