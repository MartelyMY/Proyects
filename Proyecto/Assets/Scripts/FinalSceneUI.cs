using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controla la UI de la escena final después de una partida.
/// Permite al jugador reintentar, cambiar personajes o salir al menú principal.
/// </summary>
public class FinalSceneUI : MonoBehaviour
{
    /// <summary>
    /// Botón para reintentar la partida con los mismos personajes.
    /// </summary>
    public Button retryButton;

    /// <summary>
    /// Botón para volver a la selección de personajes.
    /// </summary>
    public Button changeCharactersButton;

    /// <summary>
    /// Botón para salir al menú principal.
    /// </summary>
    public Button exitButton;

    private void Start()
    {
        // Asignar listeners a los botones
        retryButton.onClick.AddListener(RetryMatch);
        changeCharactersButton.onClick.AddListener(GoToCharacterSelect);
        exitButton.onClick.AddListener(GoToMenu);
    }

    /// <summary>
    /// Recarga la escena de juego para reintentar la partida.
    /// </summary>
    void RetryMatch()
    {
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// Carga la escena de selección de personajes.
    /// </summary>
    void GoToCharacterSelect()
    {
        SceneManager.LoadScene("CharacterSelectScene");
    }

    /// <summary>
    /// Vuelve al menú principal del juego.
    /// </summary>
    void GoToMenu()
    {
        SceneManager.LoadScene("StartScene");
    }
}
