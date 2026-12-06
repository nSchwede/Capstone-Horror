using UnityEngine;
using UnityEngine.SceneManagement;

public class win : MonoBehaviour
{
    public GameObject winScreen;
	public GameObject otherText;
    bool paused = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Swap this for a respawn method, death animation, or UI screen
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        winScreen.SetActive(true);
        otherText.SetActive(false);
        paused = togglePause();
        
    }

    void OnGUI()
	{
		if(paused)
		{
			GUILayout.Label("Game Won");
			if(GUILayout.Button("Click me to return to menu"))
				SceneManager.LoadScene("TitleMenu");
		}
	}
	
	bool togglePause()
	{
		if(Time.timeScale == 0f)
		{
			Time.timeScale = 1f;
			return(false);
		}
		else
		{
			Time.timeScale = 0f;
			return(true);	
		}
	}
}