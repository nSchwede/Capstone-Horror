using UnityEngine;
using UnityEngine.SceneManagement;

public class death : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Swap this for a respawn method, death animation, or UI screen
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}