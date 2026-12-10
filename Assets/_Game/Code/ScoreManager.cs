using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour, IScoreManager
{
    public static ScoreManager Instance;

    public int score = 0;
    public TextMeshProUGUI scoreText;


    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "Score: " + score;
        Debug.Log("Score updated: " + score);
    }
}
