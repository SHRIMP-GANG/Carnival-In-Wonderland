using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerDeath : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {


            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("DeathScreen");
        }
        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible = true;
        //SceneManager.LoadScene("DeathScreen");
    }

}
