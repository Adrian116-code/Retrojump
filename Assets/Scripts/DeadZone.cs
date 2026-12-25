using UnityEngine;

public class DeadZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Debug.Log("se cayo xdddd");
            collision.GetComponent<RobotMove>().Morir();
        }
    }
}
