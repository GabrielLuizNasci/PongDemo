using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform playerPaddle;
    public Transform enemyPaddle;
    public BallController ballController;
    public GameObject gameOverScreen;

    public int playerScore = 0;
    public int enemyScore = 0;
    public int VictoryScore = 2;

    [Header("UI de Pontuação")]
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI enemyScoreText;

    [Header("UI de Nomes")]
    public TextMeshProUGUI playerNameText;
    public TextMeshProUGUI enemyNameText;

    // Start is called before the first frame update
    void Start()
    {
        UpdatePlayerNames();
        ResetGame();
    }

    // Update is called once per frame
    public void ResetGame()
    {
        playerPaddle.position = new Vector3(-7f, 0f, 0f);
        enemyPaddle.position = new Vector3(7f, 0f, 0f);
        ballController.ResetBall();

        playerScore = 0;
        enemyScore = 0;

        playerScoreText.text = playerScore.ToString();
        enemyScoreText.text = enemyScore.ToString();
        
        gameOverScreen.SetActive(false);
    }

    private void UpdatePlayerNames()
    {
        if (SaveController.Instance != null)
        {
            playerNameText.text = SaveController.Instance.playerName;
            enemyNameText.text = SaveController.Instance.enemyName;
        }
    }

    public void setPlayerScore()
    {
        playerScore++;
        playerScoreText.text = playerScore.ToString();
        CheckVictory();
    }

    public void setEnemyScore()
    {
        enemyScore++;
        enemyScoreText.text = enemyScore.ToString();
        CheckVictory();
    }

    public void CheckVictory()
    {
        if(enemyScore >= VictoryScore || playerScore >= VictoryScore)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true);
        if (SaveController.Instance != null)
        {
            if (playerScore > SaveController.Instance.scoreRecordP1)
            {
                SaveController.Instance.scoreRecordP1 = playerScore;
                SaveController.Instance.nameRecordP1 = SaveController.Instance.playerName;
            }

            if (enemyScore > SaveController.Instance.scoreRecordP2)
            {
                SaveController.Instance.scoreRecordP2 = enemyScore;
                SaveController.Instance.nameRecordP2 = SaveController.Instance.enemyName;
            }

            if (playerScore > 0 || enemyScore > 0)
            {
                SaveController.Instance.hasAnyRecord = true;
            }
        }
        Invoke("LoadMenu", 2f);
    }

    private void LoadMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
