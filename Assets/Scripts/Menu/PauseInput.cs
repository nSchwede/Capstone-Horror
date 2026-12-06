using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pause : MonoBehaviour
{
	bool paused = false;

	private KeyCode escape = KeyCode.Escape;
	void Update()
	{
		if(Input.GetKeyDown(escape))
			paused = togglePause();
	}
	
	void OnGUI()
	{
		if(paused)
		{
			GUILayout.Label("Game is paused!");
			if(GUILayout.Button("Click me to return to main menu"))
				SceneManager.LoadScene("TitleMenu");
		}
	}
	
	bool togglePause()
	{
		if(Time.timeScale == 0f)
		{
			Cursor.lockState = CursorLockMode.Locked;
        	Cursor.visible = false;
			Time.timeScale = 1f;
			return(false);
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
        	Cursor.visible = true;
			Time.timeScale = 0f;
			return(true);	
		}
	}
}