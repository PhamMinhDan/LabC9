using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class MenuController6 : MonoBehaviour
{
    void Start()
    {
        LoadGame();
    }

    void LoadGame()
    {
        string path = Application.persistentDataPath + "/save.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            Debug.Log("Score: " + data.score);
            Debug.Log("Level: " + data.level);
        }
        else
        {
            Debug.Log("Chưa có file save");
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
}