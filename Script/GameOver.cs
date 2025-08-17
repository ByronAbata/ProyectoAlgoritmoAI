using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameOverManager : MonoBehaviour
{
    public Transform player;
    public float fallThreshold = -5f;

    [Header("UI")]
    public GameObject gameOverPanel; // Referencia al panel del Canvas

    private bool gameOver = false;

    void Update()
    {
        if (!gameOver && player.position.y < fallThreshold)
        {
            GameOver();
        }

        // Si el juego está terminado y el jugador presiona ENTER
        if (gameOver && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            RestartLevel();
        }
    }

    void GameOver()
    {
        gameOver = true;
        Debug.Log("¡Game Over! El jugador cayó del tablero.");

        // Mostrar la UI
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Pausar el tiempo del juego (opcional)
        Time.timeScale = 0f;

        // (Opcional) Mostrar el cursor
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void RestartLevel()
    {
        Time.timeScale = 1f; // Volver a velocidad normal
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
