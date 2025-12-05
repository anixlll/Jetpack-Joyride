using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Score Settings")]
    public TMP_Text scoreText;
    public float playerScore;
    public float scorePerTick = 1f;
    
    [Header("HighScore Settings")]
    public TMP_Text highScoreText;
    private float highScore;

    [Header("GameSpeed Settings")]
    public float speedIncreaseRate = 0.10f;
    public static float obstacleSpeed = 5f;
    public static bool isSlowingDown;
    public float slowingFactor = 0.3f;
    public float maxSpeed = 20f;



    private void Start()
    {
        highScore = PlayerPrefs.GetInt("Best", 0);
        highScoreText.text = "Best: " + highScore.ToString();
    }

    public void AddScore()
    {
        playerScore += scorePerTick * Time.deltaTime * obstacleSpeed;
        scoreText.text = ((int)playerScore).ToString("D4");
    }

    void Update()
    {
        GetSpeed();

        if (isSlowingDown)
        {
            SlowDown();
            if (playerScore > highScore)
            {
                highScore = playerScore;
                PlayerPrefs.SetFloat("Best", highScore);
                PlayerPrefs.Save();
            }
            highScoreText.text = "Best: " + ((int)highScore).ToString();
        }
        else
        {
            AddScore();
        }
            // Debug.Log("Speed: " + obstacleSpeed);
    }
    public void SlowDown()
    {
        float step = Mathf.Max(obstacleSpeed * slowingFactor * Time.deltaTime, 0.025f);
        obstacleSpeed = Mathf.MoveTowards(obstacleSpeed, 0, step);
    }
    public void GetSpeed()
    {
        if (obstacleSpeed > maxSpeed)
        {
            obstacleSpeed = maxSpeed;
        }
        else
        {
            obstacleSpeed += speedIncreaseRate * Time.deltaTime;
        }
    }
}
