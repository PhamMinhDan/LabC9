using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController4 : MonoBehaviour
{
    void Start()
    {
        SaveData();
    }

    void SaveData()
    {
        // Tạo dữ liệu
        PlayerData data = new PlayerData();
        data.score = 500;
        data.level = 3;

        // Convert sang JSON
        string json = JsonUtility.ToJson(data);

        // Lưu vào PlayerPrefs
        PlayerPrefs.SetString("PlayerData", json);
        PlayerPrefs.Save();

        Debug.Log("Đã lưu JSON: " + json);
    }

    public void BackMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}