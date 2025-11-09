using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla la interfaz de usuario para el inicio de sesión.
/// Encargado de leer inputs, validar datos, ejecutar el login y
/// redirigir al menú correspondiente.
/// </summary>
public class LoginUI : MonoBehaviour
{
    [Header("Campos de Login")]
    public TMP_InputField usernameInput;   // Campo de texto para el nombre de usuario
    public TMP_InputField passwordInput;   // Campo de texto para la contraseña
    public TMP_Text feedbackText;          // Mensajes de error/estado
    public Button loginButton;             // Botón para iniciar sesión
    public Button registerButton;          // Botón para ir a la pantalla de registro
    public Button backButton;              // Botón para volver al menú principal

    private void Start()
    {
        // Asocia los métodos a los botones de la UI
        loginButton.onClick.AddListener(OnLoginClicked);
        registerButton.onClick.AddListener(OnRegisterClicked);
        backButton.onClick.AddListener(OnBackClicked);
    }

    /// <summary>
    /// Ejecutado al pulsar el botón de login.
    /// Valida campos y llama al PlayerDataManager para intentar hacer login.
    /// </summary>
    private void OnLoginClicked()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text.Trim();

        // Validación simple de campos vacíos
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            feedbackText.text = "Por favor, completa todos los campos.";
            return;
        }

        feedbackText.text = "Iniciando sesión...";

        // Llama a la corrutina Login del PlayerDataManager
        StartCoroutine(PlayerDataManager.Instance.Login(username, password, OnLoginResponse));
    }

    /// <summary>
    /// Callback que recibe la respuesta del login desde PlayerDataManager.
    /// </summary>
    private void OnLoginResponse(bool success, string message)
    {
        // Muestra el mensaje recibido del servidor
        feedbackText.text = message;

        // Si el login fue exitoso, se procede a cargar los datos del usuario
        if (success)
        {
            StartCoroutine(LoadPlayerDataAndGoToMenu());
        }
    }

    /// <summary>
    /// Carga todos los datos del jugador y al finalizar entra al menú principal.
    /// </summary>
    private IEnumerator LoadPlayerDataAndGoToMenu()
    {
        yield return PlayerDataManager.Instance.FetchAllPlayerData();
        SceneManager.LoadScene("MenuScene");
    }

    /// <summary>
    /// Abre la escena de registro.
    /// </summary>
    private void OnRegisterClicked()
    {
        SceneManager.LoadScene("RegisterScene");
    }

    /// <summary>
    /// Vuelve al menú principal desde la pantalla de login.
    /// </summary>
    private void OnBackClicked()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
