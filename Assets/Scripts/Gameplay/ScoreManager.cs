using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour {
    public static ScoreManager instance;

    public TMP_Text scoreText;
    int score = 0;

    private void Awake() {
        // create instance of Score manager that can be used across other scripts
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        scoreText.text = score.ToString();
    }

    public void AddPoint() {
        score += 1;
        scoreText.text = score.ToString();
    }
}
