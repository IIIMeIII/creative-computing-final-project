using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour {
    int score;
    public TextMeshProUGUI scoreNumText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        score = 0;
        Coin.OnCoinCollect += IncreaseScore;
        scoreNumText.text = score.ToString();
    }

    void IncreaseScore(int amount) {
        score += amount;
        scoreNumText.text = score.ToString();
    }
}