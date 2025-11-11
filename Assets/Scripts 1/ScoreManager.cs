using System;
using TMPro;
using UnityEngine;


public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highscoreText;
    private int score;
    private int highScore = 0;

    private void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore" , 0);
        scoreText.text = score.ToString();
        highscoreText.text ="HIGH SCORE: " + highScore.ToString();
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Skor: " + score);
        scoreText.text = score.ToString();
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
        }
    }

    public void SubtractScore(int amount)
    {
        score -= amount;
        Debug.Log("Skor azaldı!: " + score);
        scoreText.text = score.ToString();
    }
}

