using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Enemgio : MonoBehaviour
{
    private Animator Animator;
    private int Health = 2;

    public float speed = 2f;
    public float chaseDistance = 2f;

    private Rigidbody2D rb;
    private int direction = 1;
    private float patrolTimer;

    public float patrolChangeTime = 3f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
    }

    void Update()
    {
        Movimiento();
    }

    private void Movimiento()
    {
        RobotMove objetivo = RobotMove.MasCercano(transform.position);
        if (objetivo == null) return;

        float distance = Vector2.Distance( transform.position, objetivo.transform.position);

        if (distance < chaseDistance)
        {
            Vector2 targetDirection =
                (objetivo.transform.position - transform.position).normalized;

            rb.linearVelocity = new Vector2( targetDirection.x * speed, rb.linearVelocity.y);

            if (targetDirection.x >= 0)
                transform.localScale = new Vector3(1, 1, 1);
            else
                transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            patrolTimer += Time.deltaTime;

            rb.linearVelocity = new Vector2( direction * speed, rb.linearVelocity.y
            );

            if (patrolTimer >= patrolChangeTime)
            {
                direction *= -1;
                patrolTimer = 0f;
            }

            if (direction > 0)
                transform.localScale = new Vector3(1, 1, 1);
            else
                transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Vector2 directionDamage = new Vector2( transform.position.x, 0);

            RobotMove robotScript =collision.gameObject.GetComponent<RobotMove>();

            robotScript.rDamage(directionDamage, 1);

            //collision.gameObject.GetComponent<RobotMove>().rDamage(directionDamage, 1);
        }

        //// Matar jugador
        //if (collision.gameObject == ROBOT)
        //{
        //    Destroy(ROBOT);
        //}
    }

    public void Hit()
    {
        Health = Health - 1;
        SonidoNivel.SonarSiSeVe(Health == 0 ? Efecto.MuerteEnemigo : Efecto.GolpeEnemigo, transform.position);

        if (Health == 0)
            Destroy(gameObject);
    }
}