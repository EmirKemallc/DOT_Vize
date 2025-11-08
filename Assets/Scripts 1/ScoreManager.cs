using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int score;

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Skor: " + score);
    }

    public void SubtractScore(int amount)
    {
        score -= amount;
        Debug.Log("Skor azaldı!: " + score);
    }
}

