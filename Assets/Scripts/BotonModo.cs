using TMPro;
using UnityEngine;

// Boton del menu que alterna entre Solo y 2 jugadores
[RequireComponent(typeof(Collider2D))]
public class BotonModo : MonoBehaviour
{
    [SerializeField] private TMP_Text Texto;

    void Start()
    {
        MostrarModo();
    }

    private void OnMouseDown()
    {
        ModoJuego.DosJugadores = !ModoJuego.DosJugadores;
        MostrarModo();
    }

    private void MostrarModo()
    {
        Texto.text = ModoJuego.DosJugadores ? "MODO: 2 JUGADORES" : "MODO: SOLO";
    }
}
