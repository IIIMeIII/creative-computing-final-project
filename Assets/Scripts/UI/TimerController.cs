using System;
using TMPro;
using UnityEngine;

public class TimerController : MonoBehaviour {
    [SerializeField] float startTime;
    float timeLeft;

    [SerializeField] TextMeshProUGUI timerText;

    public static event Action OnGameEnd;

    void Start() {
        timeLeft = startTime; 
        timerText.text = timeLeft.ToString();
        FormatToMinutes();
    }

    // Update is called once per frame
    void Update() {
        if(timeLeft > 0) {
            // start timer
            timeLeft -= Time.deltaTime;
            UpdateTimerDisplay();
        }
        else {
            // change to game over screen
            OnGameEnd.Invoke();
        }
    }

    void UpdateTimerDisplay() {
        if(timeLeft >= 60) {
            FormatToMinutes();
        }
        else {
            timerText.text = timeLeft.ToString("0.00");
        }
    }
     
    void FormatToMinutes() {
        float mins = Mathf.FloorToInt(timeLeft / 60);
        float secs = Mathf.FloorToInt(timeLeft % 60);

        timerText.text = string.Format("{0:00}:{1:00}", mins, secs);
    }
}