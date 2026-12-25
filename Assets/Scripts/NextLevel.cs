using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            int siguiente = SceneManager.GetActiveScene().buildIndex + 1;

            // Tras el ultimo nivel se vuelve al menu
            if (siguiente < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(siguiente);
            else
                SceneManager.LoadScene("MenuPrincipal");
        }
    }
   
}
