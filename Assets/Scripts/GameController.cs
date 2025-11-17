using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
public GameObject catAgent;
public GameObject player;

    public TextMeshPro livesText;

    public GameObject gameOverPanel;

    public int lives = 8;

    void Awake()
    {

    }

    public void PlayerTouchAgent()
    {
        lives--;
        UpdateUI();
        if (lives <= 0)
        {
            Debug.Log("Game Over!");
            //gameOverPanel.SetActive(true);
            //catAgent.GetComponent<EvadePlayerAgent>().enabled = false;
            //player.GetComponent<MovePlayer>().enabled = false;

            
        }
    }
    public void UpdateUI()
    {
        //livesText.text = "Lives: " + lives.ToString();
    }

}
