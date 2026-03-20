using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int PlayerScore = 0;
    public static int HighScore = 0;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverScreen;
    public int Firstrun = 0;

    void Start()
    {
        // Every time the scene loads, we update the UI with the static value
        highScoreText.text = "Session High: " + HighScore.ToString();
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
