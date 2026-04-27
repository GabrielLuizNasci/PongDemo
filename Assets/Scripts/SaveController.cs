using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    [Header("Cores")]
    public Color playerColor = Color.white;
    public Color enemyColor = Color.white;

    [Header("Nomes")]
    public string playerName = "Player 1";
    public string enemyName = "Player 2";

    [Header("Recorde Player 1")]
    public int scoreRecordP1 = 0;
    public string nameRecordP1 = "";

    [Header("Recorde Player 2")]
    public int scoreRecordP2 = 0;
    public string nameRecordP2 = "";

    public bool hasAnyRecord = false;

    public static SaveController Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetAllHighScores()
    {
        scoreRecordP1 = 0;
        nameRecordP1 = "";
        scoreRecordP2 = 0;
        nameRecordP2 = "";
        hasAnyRecord = false;
    }
}
