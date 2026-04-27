using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public bool isPlayerOne = true;

    public void SetName(string nameInput)
    {
        if (isPlayerOne)
        {
            SaveController.Instance.playerName = nameInput;
        }
        else
        {
            SaveController.Instance.enemyName = nameInput;
        }
    }
}
