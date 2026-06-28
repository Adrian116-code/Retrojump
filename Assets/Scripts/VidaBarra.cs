using UnityEngine;
using UnityEngine.UI;

public class VidaBarra : MonoBehaviour
{
    public Image rellenoBarra;
    private RobotMove robotMove;
    private float Full;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        robotMove = GameObject.Find("ROBOT").GetComponent<RobotMove>();
        Full = robotMove.Health;
    }

    // Update is called once per frame
    void Update()
    {
        rellenoBarra.fillAmount = robotMove.Health/Full;
    }
}
