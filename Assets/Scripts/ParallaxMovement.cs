using UnityEngine;

// Parallax de los niveles: cada hijo es una capa y su Z decide la velocidad.
// La mas lejana no se mueve; cuanto mas cerca de la camara, mas rapido pasa
public class ParallaxMovement : MonoBehaviour
{
    [Range(0.01f, 1f)]
    public float parallaxSpeed;

    private Transform cam;
    private float camInicioX;

    private Mesh[] mallas;
    private Vector2[][] uvOriginales;
    private Vector2[][] uvMovidas;
    private float[] velocidades;

    void Start()
    {
        cam = Camera.main.transform;
        camInicioX = cam.position.x;

        int capas = transform.childCount;
        mallas = new Mesh[capas];
        uvOriginales = new Vector2[capas][];
        uvMovidas = new Vector2[capas][];

        for (int i = 0; i < capas; i++)
        {
            // .mesh crea una copia propia: cada capa mueve su dibujo sin afectar a las demas
            mallas[i] = transform.GetChild(i).GetComponent<MeshFilter>().mesh;
            mallas[i].MarkDynamic();
            uvOriginales[i] = mallas[i].uv;
            uvMovidas[i] = mallas[i].uv;
        }

        CalcularVelocidades();
    }

    private void CalcularVelocidades()
    {
        velocidades = new float[mallas.Length];

        float masLejana = 0f;
        for (int i = 0; i < mallas.Length; i++)
            masLejana = Mathf.Max(masLejana, Profundidad(i));

        for (int i = 0; i < mallas.Length; i++)
            velocidades[i] = (1f - Profundidad(i) / masLejana) * parallaxSpeed;
    }

    private float Profundidad(int capa)
    {
        return transform.GetChild(capa).position.z - cam.position.z;
    }

    private void LateUpdate()
    {
        float distancia = cam.position.x - camInicioX;
        transform.position = new Vector3(cam.position.x - 1, transform.position.y, 0.5f);

        for (int i = 0; i < mallas.Length; i++) MoverDibujo(i, distancia * velocidades[i]);
    }

    // Se mueven las UV de la malla porque el shader 2D de URP (Mesh2D-Lit) ignora SetTextureOffset.
    // Las texturas necesitan Wrap Mode "Repeat" en horizontal
    private void MoverDibujo(int capa, float desplazamiento)
    {
        desplazamiento = Mathf.Repeat(desplazamiento, 1f);

        Vector2[] originales = uvOriginales[capa];
        Vector2[] movidas = uvMovidas[capa];
        for (int i = 0; i < movidas.Length; i++) movidas[i].x = originales[i].x + desplazamiento;

        mallas[capa].SetUVs(0, movidas);
    }
}
