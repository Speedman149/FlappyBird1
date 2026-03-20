using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int PlayerScore = 0;
    public int HighScore = 0;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverScreen;

    void Start()
    {
        // 1. Load the HighScore from the "notebook" when the game starts
        // If the notebook is empty, it defaults to 0.
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "current High " + HighScore.ToString();
    }

    [ContextMenu("increase score")]
    public void AddScore()
    {
        PlayerScore++;
        scoreText.text = PlayerScore.ToString();
        if(PlayerScore > HighScore)
        {
            HighScore = PlayerScore;
            highScoreText.text = "current High " + HighScore.ToString();

            PlayerPrefs.SetInt("HighScore", HighScore);
            PlayerPrefs.Save(); // This tells Unity to write it to the disk right now
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }
    public void gameOver() 
    {
        gameOverScreen.SetActive(true);
    }

}
