using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController4 : MonoBehaviour
{
    void Start()
    {
        LoadData();
    }

    void LoadData()
    {
        string json = PlayerPrefs.GetString("PlayerData", "");

        if (json != "")
        {
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("Score: " + data.score);
            Debug.Log("Level: " + data.level);
        }
        else
        {
            Debug.Log("Chưa có dữ liệu");
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
}