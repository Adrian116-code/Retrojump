using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float Speed;
    [SerializeField] private float Duracion = 3f; // Segundos antes de desaparecer si no choca con nada
    [HideInInspector] public bool DeJugador;
    private Rigidbody2D Rigidbody2D;
    private Vector2 Direction;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Destroy(gameObject, Duracion);
    }

    // Update is called once per frame
    void Update()
    {
        Rigidbody2D.linearVelocity = Direction * Speed;
    }

    public void SetDirection(Vector2 direction)
    {
        Direction = direction; 
    }

    public void DestroyBullet()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Curas, meta y zona de caida no paran las balas (otra bala si)
        if (collision.isTrigger && collision.GetComponent<Bullet>() == null) return;

        RobotMove robot = collision.GetComponent<RobotMove>();
        Jhon jhon = collision.GetComponent<Jhon>();
        Enemgio enemgio = collision.GetComponent<Enemgio>();

        // Las balas de un jugador atraviesan a su companero
        if (robot != null && DeJugador) return;

        if (robot != null)
        {
            robot.Hit();
        }
        if (jhon != null)
        {
            jhon.Hit();
        }
        if (enemgio !=null)
        {
            enemgio.Hit();
        }

        // Ni personaje ni otra bala: ha dado contra el escenario
        if (robot == null && jhon == null && enemgio == null && !collision.isTrigger)
        {
            SonidoNivel.SonarSiSeVe(Efecto.ImpactoMuro, transform.position);
        }

        DestroyBullet();

    }   
}
