using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controla la UI de la escena de Game Over en el modo Arena.
/// Permite al jugador reintentar la arena o salir al menú principal.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    /// <summary>
    /// Botón para reintentar la arena desde el inicio.
    /// </summary>
    public Button retryButton;

    /// <summary>
    /// Botón para salir al menú principal.
    /// </summary>
    public Button exitButton;

    private void Start()
    {
        // Asignar listeners a los botones
        retryButton.onClick.AddListener(RetryArena);
        exitButton.onClick.AddListener(GoToMenu);
    }

    /// <summary>
    /// Recarga la escena de la arena para reiniciar la partida.
    /// </summary>
    void RetryArena()
    {
        SceneManager.LoadScene("ArenaScene");
    }

    /// <summary>
    /// Vuelve al menú principal del juego.
    /// </summary>
    void GoToMenu()
    {
        SceneManager.LoadScene("StartScene");
    }
}
