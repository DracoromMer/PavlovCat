using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
public GameObject catAgent;
public GameObject player;

    public UiManager uiManager;

    public int lives = 8;

    void Awake()
    {
        uiManager.UpdateLives(lives);
    }

    public void PlayerTouchAgent()
    {
        lives--;
        uiManager.UpdateLives(lives);
        if (lives <= 0)
        {
            Debug.Log("Game Over!");
            uiManager.ShowGameOver();
            catAgent.GetComponent<EvadePlayerAgent>().enabled = false;
            player.GetComponent<MovePlayer>().enabled = false;

            
        }
    }
}
