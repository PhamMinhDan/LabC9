using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        GameData.playerScore = 100;
        SceneManager.LoadScene("Game");
    }
}