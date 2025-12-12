using UnityEngine;
using UnityEngine.SceneManagement; // Para poder cargar escenas
using UnityEngine.UI; // Para manejar botones
using TMPro; // Para manejar texto con TextMeshPro

/// <summary>
/// Controla la interfaz del menú principal del juego.
/// Asigna las acciones a los botones y muestra el nombre del usuario logueado.
/// </summary>
public class MenuUI : MonoBehaviour
{
    [Header("Botones del menú")]
    public Button loginButton;          // Botón para ir a la pantalla de login
    public Button jugarButton;          // Botón para ir a la escena de juego
    public Button arenaButton;          // Botón para ir a la arena
    public Button clasificacionesButton;// Botón para ir a la escena de clasificaciones
    public Button logrosButton;         // Botón para ir a la escena de logros
    public Button opcionesButton;       // Botón para ir a la escena de opciones
    public Button startButton;          // Botón para ir a la escena de inicio

    [Header("Texto del usuario")]
    public TMP_Text userNameText;       // Texto para mostrar el nombre del jugador

    private void Start()
    {
        // Asigna listeners a cada botón para cargar la escena correspondiente
        if (loginButton != null)
            loginButton.onClick.AddListener(() => SceneManager.LoadScene("LoginScene"));

        if (jugarButton != null)
            jugarButton.onClick.AddListener(OnVersusMode);

        if (arenaButton != null)
            arenaButton.onClick.AddListener(OnArenaMode);

        if (clasificacionesButton != null)
            clasificacionesButton.onClick.AddListener(() => SceneManager.LoadScene("ScoreScene"));

        if (logrosButton != null)
            logrosButton.onClick.AddListener(() => SceneManager.LoadScene("AchievementsScene"));

        if (opcionesButton != null)
            opcionesButton.onClick.AddListener(() => SceneManager.LoadScene("OptionsScene"));

        if (startButton != null)
            startButton.onClick.AddListener(() => SceneManager.LoadScene("StartScene"));

        // Muestra el nombre del usuario en el menú
        MostrarUsuario();
    }

    /// <summary>
    /// Muestra el nombre del usuario logueado en el menú.
    /// Si no hay usuario logueado, muestra "Jugador invitado".
    /// </summary>
    private void MostrarUsuario()
    {
        if (PlayerDataManager.Instance != null && PlayerDataManager.Instance.currentUser != null)
        {
            if (!string.IsNullOrEmpty(PlayerDataManager.Instance.currentUser.nombre))
            {
                userNameText.text = "Jugador: " + PlayerDataManager.Instance.currentUser.nombre;
                return;
            }
        }

        userNameText.text = "Jugador invitado";
    }

    /// <summary>
    /// Inicia el modo versus clásico.
    /// Desactiva el modo arena y carga la escena de selección de personajes.
    /// </summary>
    private void OnVersusMode()
    {
        MatchSettings.isArenaMode = false;
        SceneManager.LoadScene("CharacterSelectScene");
    }

    /// <summary>
    /// Inicia el modo arena.
    /// Activa el modo arena y carga la escena de selección de personajes.
    /// </summary>
    private void OnArenaMode()
    {
        MatchSettings.isArenaMode = true;
        SceneManager.LoadScene("CharacterSelectScene");
    }
}
