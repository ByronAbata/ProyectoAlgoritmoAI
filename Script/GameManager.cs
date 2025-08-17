using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverUI;  // Panel UI
    public void OnGameOver()
    {
        if (gameOverUI) gameOverUI.SetActive(true);
        Time.timeScale = 0f; // opcional: pausar juego
        Debug.Log("GAME OVER");
    }
}
