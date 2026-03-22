using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController2 : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
}