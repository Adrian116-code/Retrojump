using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotMoveIJKL : MonoBehaviour
{
    public float Speed = 5f;
    public float JumpForce = 300f;
    private bool Grounded;

    private Rigidbody2D Rigidbody2D;
    private float Horizontal;

    // Start is called before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Movimiento Horizontal manual con J (Izquierda) y L (Derecha)
        Horizontal = 0f;

        if (Input.GetKey(KeyCode.J))
        {
            Horizontal = -1f;
        }
        else if (Input.GetKey(KeyCode.L))
        {
            Horizontal = 1f;
        }

        // Raycast para detectar el suelo
        Debug.DrawRay(transform.position, Vector3.down * 0.1f, Color.red);
        if (Physics2D.Raycast(transform.position, Vector3.down, 0.1f))
        {
            Grounded = true;
        }
        else 
        {
            Grounded = false;
        }

        // Salto con la tecla I (Equivalente a tu antigua W)
        if (Input.GetKeyDown(KeyCode.I) && Grounded)
        {
            Jump();
        }
    }

    private void Jump()
    {
        Rigidbody2D.AddForce(Vector2.up * JumpForce);
    }

    private void FixedUpdate()
    {
        // Se multiplica 'Horizontal' por 'Speed' para que aplique la velocidad que configures en el Inspector
        Rigidbody2D.linearVelocity = new Vector2(Horizontal * Speed, Rigidbody2D.linearVelocity.y);
    }
}