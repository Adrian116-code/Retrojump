using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotMove : MonoBehaviour
{
    public EsquemaControl Control = EsquemaControl.TecladoWASD;
    public GameObject BulletPrefab;

    // 1 o 2; decide que mando le toca
    public int Numero { get; set; } = 1;

    public int Health = 5;
    public int VidaMax = 5;
    private float LastShoot;

    public float FuerzaRebote = 3f;
    [SerializeField] private float DuracionRebote = 0.3f; // Segundos sin control tras un golpe
    private float FinRebote;
    public float Speed;
    public float JumpForce;

    public bool RDamage;
    private bool Grounded;
    public bool dead = false;

    private Animator Animator;
    private Rigidbody2D Rigidbody2D;
    private float Horizontal;

    // Jugadores que hay ahora en la escena (se apuntan y se borran solos)
    public static readonly List<RobotMove> Jugadores = new List<RobotMove>();

    // Solo cuenta como suelo lo que esta debajo (normal hacia arriba); ignora triggers
    private ContactFilter2D FiltroSuelo;

    void OnEnable()
    {
        Jugadores.Add(this);
    }

    void OnDisable()
    {
        Jugadores.Remove(this);
    }

    // Jugador vivo mas cercano a un punto, o null si no queda ninguno
    public static RobotMove MasCercano(Vector2 punto)
    {
        RobotMove cercano = null;
        float menor = Mathf.Infinity;

        foreach (RobotMove jugador in Jugadores)
        {
            if (jugador.dead) continue;

            float distancia = Vector2.Distance(punto, jugador.transform.position);
            if (distancia < menor)
            {
                menor = distancia;
                cercano = jugador;
            }
        }

        return cercano;
    }

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
        Health = VidaMax;
        FiltroSuelo.SetNormalAngle(45f, 135f);
    }

    void Update()
    {
        // En pausa no se acumulan saltos ni disparos
        if (dead || Time.timeScale == 0f) return;

        Horizontal = ControlesJugador.Horizontal(Control, Numero);

        // Flip sprite
        if (!RDamage)
        {
            if (Horizontal < 0.0f)
                Girar(-1.0f);
            else if (Horizontal > 0.0f)
                Girar(1.0f);
        }

        // Running animation
        Animar("running", Horizontal != 0.0f);

        // Ground check
        Grounded = Rigidbody2D.IsTouching(FiltroSuelo);

        // Jump
        if (ControlesJugador.SaltoPulsado(Control, Numero) && Grounded && !RDamage)
        {
            Jump();
        }

        // Shoot
        if (ControlesJugador.DisparoMantenido(Control, Numero) && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }

        Animar("damage", RDamage);
    }

    private void FixedUpdate()
    {
        if (dead) return;

        // Durante el rebote manda el empuje del golpe, no las teclas
        if (Time.time < FinRebote) return;

        float avance = SeAlejaDemasiado() ? 0f : Horizontal;
        Rigidbody2D.linearVelocity = new Vector2(avance * Speed, Rigidbody2D.linearVelocity.y);
    }

    // Con dos jugadores, nadie puede salirse de la pantalla compartida
    private bool SeAlejaDemasiado()
    {
        foreach (RobotMove otro in Jugadores)
        {
            if (otro == this || otro.dead) continue;

            float separacion = transform.position.x - otro.transform.position.x;
            if (separacion * Horizontal > 0f && Mathf.Abs(separacion) >= Camara.SeparacionMaxima) return true;
        }

        return false;
    }

    // Mira a un lado u otro sin cambiar el tamano del personaje
    private void Girar(float sentido)
    {
        Vector3 escala = transform.localScale;
        escala.x = Mathf.Abs(escala.x) * sentido;
        transform.localScale = escala;
    }

    // Los personajes de las escenas de prueba no tienen Animator
    private void Animar(string parametro, bool valor)
    {
        if (Animator != null) Animator.SetBool(parametro, valor);
    }

    private void Shoot()
    {
        Vector3 direction;

        if (transform.localScale.x > 0.0f)
            direction = Vector3.right;
        else
            direction = Vector3.left;

        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.1f, Quaternion.identity);

        Bullet bala = bullet.GetComponent<Bullet>();
        bala.SetDirection(direction);
        bala.DeJugador = true;

        SonidoNivel.Sonar(Efecto.Disparo);
    }

    private void Jump()
    {
        Rigidbody2D.AddForce(Vector2.up * JumpForce);
        SonidoNivel.Sonar(Efecto.Salto);
    }

    public void Hit()
    {
        if (dead) return;

        Health--;
        SonidoNivel.Sonar(Efecto.GolpeJugador);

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
            SonidoNivel.Sonar(Efecto.GolpeJugador);

            if (Health <= 0)
            {
                StartCoroutine(DieRoutine());
                return;
            }

            if (!dead)
            {
                Vector2 rebote = new Vector2(transform.position.x - direction.x, 1).normalized;
                Rigidbody2D.linearVelocity = new Vector2(0f, Rigidbody2D.linearVelocity.y);
                Rigidbody2D.AddForce(rebote * FuerzaRebote,ForceMode2D.Impulse);
                FinRebote = Time.time + DuracionRebote;
            }
        }
    }

    // Muerte inmediata: no depende de la invulnerabilidad tras un golpe
    public void Morir()
    {
        if (dead) return;

        Health = 0;
        SonidoNivel.Sonar(Efecto.GolpeJugador);
        RDamage = false;
        Animar("damage", false);
        StartCoroutine(DieRoutine());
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

        Animar("dead", true);
        Rigidbody2D.linearVelocity = Vector2.zero;
        Rigidbody2D.gravityScale = 0f;
        Rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

        GetComponent<Collider2D>().enabled = false;

        // esperar animación
        yield return new WaitForSeconds(1.2f);

        // Game Over solo cuando no queda ningún jugador vivo
        if (GameManager.Instance != null && MasCercano(transform.position) == null)
        {
            GameManager.Instance.GameOver();
        }

        Destroy(gameObject);
    }
}