using UnityEngine;
using UnityEngine.SceneManagement;

public class WinOnTouch : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Вы выиграли!");

            SceneManager.LoadScene(0);
        }
    }
}
