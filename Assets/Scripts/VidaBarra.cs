using UnityEngine;
using UnityEngine.UI;

public class VidaBarra : MonoBehaviour
{
    public Image rellenoBarra;
    public RobotMove Jugador;
    // Update is called once per frame
    void Update()
    {
        // Si el jugador ya no existe, la barra se queda vacia
        rellenoBarra.fillAmount = Jugador == null ? 0f : (float)Jugador.Health / Jugador.VidaMax;
    }
}
