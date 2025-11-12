using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public Transform playerTransform;
    public Transform evadeAgentTransform;

    public TextMeshPro livesText;

    public int lives = 3;

    void Awake()
    {

    }

    public void PlayerTouchAgent()
    {
        lives--;
        UpdateUI();
        if (lives <= 0)
        {
            // Handle game over logic here
            Debug.Log("Game Over!");
        }
    }
    public void UpdateUI()
    {
        livesText.text = "Lives: " + lives.ToString();
    }

}
