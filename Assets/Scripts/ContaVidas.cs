using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ContaVidas : MonoBehaviour
{
    public TextMeshProUGUI livesText;

    public CatBrainCEO CatController;

    public GameObject gameOver;
    public int lives;
    // Start is called before the first frame update
    void Start()
    {
        lives = 9;
        SetLifeText();
    }

    void SetLifeText()
    {
    livesText.text = lives.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Pegou()
    {
      lives --;  
      Debug.Log("Funcionou2");
      SetLifeText();

      if (lives <= 0)
        {
            Resetar();
        }
    }

    public void Resetar()
    {
        gameOver.gameObject.SetActive(true);
        lives = 9;
        SetLifeText();
    }
}
