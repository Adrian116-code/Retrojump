using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotMove : MonoBehaviour
{
    public GameObject BulletPrefab;

    public int Health = 5;
    public int VidaMax = 5;
    private float LastShoot;

    public float FuerzaRebote = 3f;
    public float Speed;
    public float JumpForce;

    public bool RDamage;
    private bool Grounded;
    public bool dead = false;

    private Animator Animator;
    private Rigidbody2D Rigidbody2D;
    private float Horizontal;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
        Health = VidaMax;
    }

    void Update()
    {
        if (dead) return;

        Horizontal = Input.GetAxisRaw("Horizontal");

        // Flip sprite
        if (!RDamage)
        {
            if (Horizontal < 0.0f)
                transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
            else if (Horizontal > 0.0f)
                transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        }

        // Running animation
        Animator.SetBool("running", Horizontal != 0.0f);

        // Ground check
        Debug.DrawRay(transform.position, Vector3.down * 0.1f, Color.red);

        if (Physics2D.Raycast(transform.position, Vector3.down, 0.1f))
            Grounded = true;
        else
            Grounded = false;

        // Jump
        if (Input.GetKeyDown(KeyCode.W) && Grounded && !RDamage)
        {
            Jump();
        }

        // Shoot
        if (Input.GetKey(KeyCode.Space) && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }

        Animator.SetBool("damage", RDamage);
    }

    private void FixedUpdate()
    {
        if (dead) return;

        Rigidbody2D.linearVelocity = new Vector2(Horizontal, Rigidbody2D.linearVelocity.y);
    }

    private void Shoot()
    {
        Vector3 direction;

        if (transform.localScale.x == 1.0f)
            direction = Vector3.right;
        else
            direction = Vector3.left;

        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.1f, Quaternion.identity);

        bullet.GetComponent<Bullet>().SetDirection(direction);
    }

    private void Jump()
    {
        Rigidbody2D.AddForce(Vector2.up * JumpForce);
    }

    public void Hit()
    {
        if (dead) return;

        Health--;

        if (Health <= 0)
        {
            StartCoroutine(DieRoutine());
            return;
        }
    }

    public void rDamage(Vector2 direction, int cantDamage)
    {
        if (!RDamage)
        {
            RDamage = true;
            Health -= cantDamage;

            if (Health <= 0)
            {
                StartCoroutine(DieRoutine());
                return;
            }

            if (!dead)
            {
                Vector2 rebote = new Vector2(transform.position.x - direction.x, 1).normalized;
                Rigidbody2D.AddForce(rebote * FuerzaRebote,ForceMode2D.Impulse);
            }
        }
    }

    public void DesactiveDamage()
    {
        RDamage = false;
        Rigidbody2D.linearVelocity = Vector2.zero;
    }

    public void CurarVida(int canditad)
    {
        Health += canditad;
        if(Health > VidaMax)
        {
            Health = VidaMax;
        }
    }

    private IEnumerator DieRoutine()
    {
        dead = true;

        Animator.SetBool("dead", true);
        Rigidbody2D.linearVelocity = Vector2.zero;
        Rigidbody2D.gravityScale = 0f;
        Rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

        GetComponent<Collider2D>().enabled = false;

        // esperar animación
        yield return new WaitForSeconds(1.2f);

        // ahora sí mostrar Game Over
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }

        Destroy(gameObject);
    }
}