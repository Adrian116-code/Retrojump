using System;
using UnityEngine;

public enum Efecto
{
    Disparo,
    DisparoEnemigo,
    Salto,
    GolpeJugador,
    GolpeEnemigo,
    MuerteEnemigo,
    ImpactoMuro
}

// Musica y efectos de los niveles. Todo se ajusta en el prefab SonidoNivel
public class SonidoNivel : MonoBehaviour
{
    [Serializable]
    private struct Audio
    {
        public Efecto Efecto;
        public AudioClip Clip;
        [Range(0f, 1f)] public float Volumen;
    }

    // Dos efectos iguales casi a la vez solo suman volumen: se queda el primero
    private const float Intervalo = 0.05f;

    [SerializeField] private AudioSource Efectos;
    [SerializeField] private Audio[] Audios;

    private static SonidoNivel Actual;

    private float[] UltimaVez;

    void Awake()
    {
        Actual = this;

        UltimaVez = new float[Enum.GetValues(typeof(Efecto)).Length];
        for (int i = 0; i < UltimaVez.Length; i++) UltimaVez[i] = -Intervalo;
    }

    // En las escenas sin SonidoNivel no hace nada
    public static void Sonar(Efecto efecto)
    {
        if (Actual != null) Actual.Reproducir(efecto);
    }

    // Para lo que puede pasar fuera de pantalla: solo suena si se ve
    public static void SonarSiSeVe(Efecto efecto, Vector3 posicion)
    {
        Camera camara = Camera.main;
        if (camara == null) return;

        Vector3 punto = camara.WorldToViewportPoint(posicion);
        if (punto.x >= 0f && punto.x <= 1f && punto.y >= 0f && punto.y <= 1f) Sonar(efecto);
    }

    private void Reproducir(Efecto efecto)
    {
        if (Time.unscaledTime - UltimaVez[(int)efecto] < Intervalo) return;
        UltimaVez[(int)efecto] = Time.unscaledTime;

        foreach (Audio audio in Audios)
        {
            if (audio.Efecto == efecto && audio.Clip != null) Efectos.PlayOneShot(audio.Clip, audio.Volumen);
        }
    }
}
