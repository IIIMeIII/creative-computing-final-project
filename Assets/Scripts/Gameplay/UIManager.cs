using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject pauseUI;
    public void OnPausePress() {
        pauseUI.SetActive(true);
        Debug.Log("Paused");
    }

    public void OnResumePressed() {
        pauseUI.SetActive(false);
    }

    public void OnBTMPressed() {
        Debug.Log("will go back to menu");
    }
}