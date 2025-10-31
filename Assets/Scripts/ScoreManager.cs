using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public int currentScore = 0;
    public TextMeshProUGUI scoreText;
    // Start is called before the first frame update

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        UpdateScoreText();
    }

    // Update is called once per frame
    public void AddScore(int pointsToAdd)
    {
        currentScore += pointsToAdd;
        UpdateScoreText();
    }

    public void LoseScore(int pointsToMinus)
    {
        currentScore -= pointsToMinus;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore.ToString();
        }
    }
}
