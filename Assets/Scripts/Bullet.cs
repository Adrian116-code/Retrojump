using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float Speed;
    private Rigidbody2D Rigidbody2D;
    private Vector2 Direction;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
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
        RobotMove robot = collision.GetComponent<RobotMove>();
        Jhon jhon = collision.GetComponent<Jhon>();
        Enemgio enemgio = collision.GetComponent<Enemgio>();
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
        DestroyBullet();

    }   
}
