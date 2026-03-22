using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController3 : MonoBehaviour
{
    void Start()
    {
        LoadHighScore();
    }

    void LoadHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log("HighScore: " + highScore);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
}