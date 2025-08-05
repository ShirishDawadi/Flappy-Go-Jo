using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public int playerScore;
    public Text score;
    public GameObject GameOverScreen;
    public Text HighScore;


    public void Start()
    {
        HighScore.text = PlayerPrefs.GetInt("HighScore").ToString();
    }
    public void updateScore(int scoreToAdd)
    {
        playerScore=playerScore + scoreToAdd;
        score.text=playerScore.ToString();

        if (playerScore > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore",playerScore);
            HighScore.text= playerScore.ToString();
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        GameOverScreen.SetActive(true);
    }
}
