using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour {
    int playerScore;
    int agentScore;

    public GameObject gameOverScreen;
    public TextMeshProUGUI playerScoreNumText;
    public TextMeshProUGUI agentScoreNumText;

    public TextMeshProUGUI playerDistanceNumText;
    public TextMeshProUGUI playerBestDistanceNumText;

    public TextMeshProUGUI playerFinalScoreNumText;
    public TextMeshProUGUI agentFinalScoreNumText;

    DistanceTracker playerTracker;
    DistanceTracker agentTracker;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GameObject agent = GameObject.FindGameObjectWithTag("Agent");

        if(player != null) {
            playerTracker = player.GetComponent<DistanceTracker>();
        }

        if(agent != null) {
            agentTracker = agent.GetComponent<DistanceTracker>();
        }

        playerScore = 0;
        agentScore = 0;

        Coin.OnCoinCollect += IncreaseScore;
        TimerController.OnGameEnd += GameOveScreen;

        playerScoreNumText.text = playerScore.ToString();
        agentScoreNumText.text = agentScore.ToString();

        playerDistanceNumText.text = Mathf.FloorToInt(playerTracker.TotalDistance).ToString();
        playerBestDistanceNumText.text = Mathf.FloorToInt(playerTracker.BestDistance).ToString();

        if(gameOverScreen != null) {
            gameOverScreen.SetActive(false);
        }
        Time.timeScale = 1;
    }


    void Update() {
        UpdateUI();
    }

    private void GameOveScreen() {
        Time.timeScale = 0;
        int playerFinalScore = Mathf.FloorToInt(playerTracker.BestDistance + playerScore);
        int agentFinalScore = Mathf.FloorToInt(agentTracker.BestDistance + agentScore);

        if(gameOverScreen != null) {
            gameOverScreen.SetActive(true);
        }

        playerFinalScoreNumText.text = playerFinalScore.ToString();
        agentFinalScoreNumText.text = agentFinalScore.ToString();
    }

    public void PlayAgain() {
        var currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name, LoadSceneMode.Single);
    }

    public void StartMenu() {
        SceneManager.LoadScene("StartMenu");
    }

    void IncreaseScore(int amount, GameObject collector) {
        if(collector.CompareTag("Player")) {
            playerScore += amount;
            playerScoreNumText.text = playerScore.ToString();
        }
        else if(collector.CompareTag("Agent")) {
            agentScore += amount;
            agentScoreNumText.text = agentScore.ToString();
        }
    }

    void UpdateUI() {
        if(playerTracker != null && playerDistanceNumText != null) {
            playerDistanceNumText.text = Mathf.FloorToInt(playerTracker.TotalDistance).ToString();
        }

        if(playerTracker != null && playerBestDistanceNumText != null) {
            playerBestDistanceNumText.text = Mathf.FloorToInt(playerTracker.BestDistance).ToString();
        }
    }
}