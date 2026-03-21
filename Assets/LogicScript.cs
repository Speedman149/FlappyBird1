using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using System.Collections;

public class LogicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int PlayerScore = 0;
    public static int HighScore = 0;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverScreen;
    public AudioSource jumpSound;
    public AudioSource restartGameSound;
    public AudioSource hitSound;
    public int Firstrun = 0;

    void Start()
    {
        // Every time the scene loads, we update the UI with the static value
        highScoreText.text = "Session High: " + HighScore.ToString();
    }

    [ContextMenu("increase score")]
    public void AddScore()
    {
        if(!gameOverScreen.activeSelf)
        {
            PlayerScore++;
            scoreText.text = PlayerScore.ToString();
            if (PlayerScore > HighScore)
            {
                HighScore = PlayerScore;
                highScoreText.text = "current High " + HighScore.ToString();


            }
        }
        
    }

    public void restartGame()
    {
        StartCoroutine(WaitAndRestart());


    }
    IEnumerator WaitAndRestart()
    {
        // 1. Play the sound
        restartGameSound.Play();

        // 2. Wait. (0.5 seconds is usually enough for a "click" or "shwoosh")
        // Or use restartGameSound.clip.length to wait for the whole sound.
        yield return new WaitForSeconds(0.5f);

        // 3. Now load the scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void gameOver() 
    {
        hitSound.Play();
        gameOverScreen.SetActive(true);
    }
    public void playJumpSound()
    {
        jumpSound.Play();
    }
    public void playHitSound() 
    { 
        hitSound.Play();
    }

}
