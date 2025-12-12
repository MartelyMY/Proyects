using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// UI de victoria en el modo Arena.
/// Permite al jugador volver al menú principal.
/// </summary>
public class VictoryArenaUI : MonoBehaviour
{
    [Header("Botones UI")]
    public Button exitButton;

    private void Start()
    {
        if (exitButton != null)
            exitButton.onClick.AddListener(GoToMenu);
        else
            Debug.LogWarning("VictoryArenaUI: exitButton no asignado.");
    }

    /// <summary>
    /// Carga la escena de inicio.
    /// </summary>
    void GoToMenu()
    {
        SceneManager.LoadScene("StartScene");
    }
}
