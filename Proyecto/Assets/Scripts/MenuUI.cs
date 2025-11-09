using UnityEngine;
using UnityEngine.SceneManagement; // Para poder cargar escenas
using UnityEngine.UI; // Para manejar botones
using TMPro; // Para manejar texto con TextMeshPro

public class MenuUI : MonoBehaviour
{
    [Header("Botones del menú")]
    public Button loginButton;         // Botón para ir a la pantalla de login
    public Button jugarButton;         // Botón para ir a la escena de juego
    public Button arenaButton;         // Botón para ir a la arena (si existe)
    public Button clasificacionesButton; // Botón para ir a la escena de clasificaciones
    public Button logrosButton;        // Botón para ir a la escena de logros
    public Button opcionesButton;      // Botón para ir a la escena de opciones

    [Header("Texto del usuario")]
    public TMP_Text userNameText;      // Texto para mostrar el nombre del jugador

    private void Start()
    {
        // Asigna listeners a cada botón para cargar la escena correspondiente
        if (loginButton != null)
            loginButton.onClick.AddListener(() => SceneManager.LoadScene("LoginScene"));

        if (jugarButton != null)
            jugarButton.onClick.AddListener(() => SceneManager.LoadScene("GameScene"));

        if (clasificacionesButton != null)
            clasificacionesButton.onClick.AddListener(() => SceneManager.LoadScene("ScoreScene"));

        if (logrosButton != null)
            logrosButton.onClick.AddListener(() => SceneManager.LoadScene("AchievementsScene"));

        if (opcionesButton != null)
            opcionesButton.onClick.AddListener(() => SceneManager.LoadScene("OptionsScene"));

        // Muestra el nombre del usuario en el menú
        MostrarUsuario();
    }

    private void MostrarUsuario()
    {
        // Verifica que PlayerDataManager y currentUser existan
        if (PlayerDataManager.Instance != null && PlayerDataManager.Instance.currentUser != null)
        {
            if (!string.IsNullOrEmpty(PlayerDataManager.Instance.currentUser.nombre))
            {
                // Muestra el nombre del jugador
                userNameText.text = "Jugador: " + PlayerDataManager.Instance.currentUser.nombre;
                return;
            }
        }

        // Si no hay usuario logueado, muestra "Jugador invitado"
        userNameText.text = "Jugador invitado";
    }
}
