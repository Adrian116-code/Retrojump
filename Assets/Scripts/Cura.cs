using UnityEngine;

public class Cura : MonoBehaviour
{
    public int cura = 1;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            RobotMove robot = collision.gameObject.GetComponent<RobotMove>();
            robot.CurarVida(cura);
            Destroy(gameObject);
        }
    }
}
