using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class GameController6 : MonoBehaviour
{
    void Start()
    {
        SaveGame();
    }

    void SaveGame()
    {
        SaveData data = new SaveData();
        data.score = 999;
        data.level = 5;

        string json = JsonUtility.ToJson(data);

        string path = Application.persistentDataPath + "/save.json";

        File.WriteAllText(path, json);

        Debug.Log("Đã lưu file tại: " + path);
    }

    public void BackMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}