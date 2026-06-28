using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private float velocidad = 2f;      // Velocidad de movimiento
    [SerializeField] private float anchoFondo = 17f;   // El ancho exacto de UNA de tus imágenes en unidades de Unity
    
    private Transform[] piezasFondo;

    void Start()
    {
        piezasFondo = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            piezasFondo[i] = transform.GetChild(i);
        }
    }

    void Update()
    {
        transform.Translate(Vector3.right * velocidad * Time.deltaTime);

        foreach (Transform pieza in piezasFondo)
        {

            if (pieza.position.x > anchoFondo * 1.5f) 
            {
                Vector3 nuevaPos = pieza.position;
                nuevaPos.x -= anchoFondo * piezasFondo.Length;
                pieza.position = nuevaPos;
            }
        }
    }
}
