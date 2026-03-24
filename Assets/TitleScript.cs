using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScript : MonoBehaviour
{
    public string title;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGameScene()
    {
        SceneManager.LoadScene(title);
    }
}
