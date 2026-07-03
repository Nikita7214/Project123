using UnityEngine;
using UnityEngine.SceneManagement;

public class Feil : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Вы проиграли!");

            SceneManager.LoadScene(0);
        }
    }
}
