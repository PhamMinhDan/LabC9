using UnityEngine;

public class GameController5 : MonoBehaviour
{
    public GameConfig config;

    void Start()
    {
        Debug.Log("Speed: " + config.playerSpeed);
        Debug.Log("Health: " + config.maxHealth);
        Debug.Log("Score: " + config.startScore);
    }
}