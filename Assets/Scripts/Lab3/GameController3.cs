using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController3 : MonoBehaviour
{
    public int score = 200;

    void Start()
    {
        SaveHighScore();
    }

    void SaveHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();

            Debug.Log("Lưu HighScore mới: " + score);
        }
        else
        {
            Debug.Log("Không có HighScore mới");
        }
    }

    // Quay lại Menu
    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}