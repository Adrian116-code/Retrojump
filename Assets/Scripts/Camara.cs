using UnityEngine;

public class Camara : MonoBehaviour
{
    
    public GameObject ROBOT;
    
    void Update()

    {
        if (ROBOT == null) return;
        Vector3 position = transform.position;
        position.x = ROBOT.transform.position.x;
        position.y = ROBOT.transform.position.y;
        transform.position = position;
    }
}
