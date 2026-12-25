using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Pausa la partida y avisa cuando un jugador se queda sin mando
public class AvisoMando : MonoBehaviour
{
    [SerializeField] private GameObject Panel;
    [SerializeField] private TMP_Text Texto;

    private readonly List<RobotMove> SinMando = new List<RobotMove>();
    private bool Pausado;

    void Awake()
    {
        Panel.SetActive(false);
    }

    void Update()
    {
        BuscarSinMando();

        // Salida por si el mando no vuelve: seguir con el teclado
        if (SinMando.Count > 0 && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            foreach (RobotMove jugador in SinMando)
            {
                ModoJuego.GuardarUsaMando(jugador.Numero, false);
                jugador.Control = ModoJuego.ControlDe(jugador.Numero);
            }

            SinMando.Clear();
        }

        if (SinMando.Count > 0) Pausar();
        else if (Pausado) Reanudar();
    }

    void OnDestroy()
    {
        if (Pausado) Time.timeScale = 1f;
    }

    private void BuscarSinMando()
    {
        SinMando.Clear();

        foreach (RobotMove jugador in RobotMove.Jugadores)
        {
            if (jugador.dead || jugador.Control != EsquemaControl.Mando) continue;
            if (Mandos.Obtener(jugador.Numero) == null) SinMando.Add(jugador);
        }
    }

    private void Pausar()
    {
        string quien = SinMando.Count > 1 ? "LOS DOS JUGADORES" : "JUGADOR " + SinMando[0].Numero;
        Texto.text = quien + ": MANDO DESCONECTADO\n\nConecta un mando para continuar\no pulsa ENTER para usar el teclado";
        Panel.SetActive(true);
        Pausado = true;
        Time.timeScale = 0f;
    }

    private void Reanudar()
    {
        Panel.SetActive(false);
        Pausado = false;
        Time.timeScale = 1f;
    }
}
