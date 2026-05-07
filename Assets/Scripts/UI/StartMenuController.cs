using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour {
    public void OnStartClick() {
        Debug.Log("Start button clicked - loading MainGame");
        SceneManager.LoadScene("MainGame", LoadSceneMode.Single);
    }

    public void OnExitClick() {
        Application.Quit();
    }
}