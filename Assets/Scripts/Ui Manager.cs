using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UiManager : MonoBehaviour
{
    [SerializeField]
    GameObject gameController;
    [SerializeField]
    GameObject LivesText;
    [SerializeField]
    GameObject gameOverPanel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateLives(int lives)
    {
       LivesText.GetComponent<TextMeshProUGUI>().text = lives.ToString(); 
    }
    
    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }
}
