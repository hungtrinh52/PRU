using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int score = 0 ;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverUI;
    private bool isGameOver = false;
    void Start()
    {
        UpdateScrore();
        gameOverUI.SetActive(false);    
    }
    void Update()
    {

    }
    public void AddScore(int points)
    {
        if (!isGameOver)
        {
            score += points;
            UpdateScrore();
        }
    }
    private void UpdateScrore()
    {
        scoreText.text=score.ToString();
    }
    public void GameOver()
    {
        if(!isGameOver)
        {
            isGameOver = true;
            score = 0;
            Time.timeScale = 0;
            gameOverUI.SetActive(true);
        }
    }
    public void RestarGame()
    {
        isGameOver = false;
        score = 0;
        UpdateScrore();
        Time.timeScale = 1;
        SceneManager.LoadScene("Map1");
    }
    public bool IsGameOver()
    {
        return isGameOver;
    }
}
