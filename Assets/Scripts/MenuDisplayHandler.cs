using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MenuDisplayHandler : MonoBehaviour
{
    [Header("Container")]
    public GameObject containerHighscores;

    [Header("Recorde Player 1")]
    public TextMeshProUGUI recordNameP1;
    public TextMeshProUGUI recordValueP1;

    [Header("Recorde Player 2")]
    public TextMeshProUGUI recordNameP2;
    public TextMeshProUGUI recordValueP2;

    void Start()
    {
        UpdateDisplay();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (SaveController.Instance != null)
            {
                SaveController.Instance.ResetAllHighScores();
                UpdateDisplay();
            }
        }
    }

    void UpdateDisplay()
    {
        if (SaveController.Instance != null && SaveController.Instance.hasAnyRecord)
        {
            containerHighscores.SetActive(true);

            recordNameP1.text = SaveController.Instance.nameRecordP1;
            recordValueP1.text =  SaveController.Instance.scoreRecordP1.ToString();

            recordNameP2.text = SaveController.Instance.nameRecordP2;
            recordValueP2.text = SaveController.Instance.scoreRecordP2.ToString();
        }
        else
        {
            if (containerHighscores != null) containerHighscores.SetActive(false);
        }
    }
}
