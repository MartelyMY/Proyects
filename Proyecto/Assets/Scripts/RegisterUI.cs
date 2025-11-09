using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RegisterUI : MonoBehaviour
{
    [Header("Campos de Registro")]
    public TMP_InputField usernameInput; // Campo para el nombre de usuario
    public TMP_InputField emailInput;    // Campo para el correo electrónico
    public TMP_InputField passwordInput; // Campo para la contraseña
    public TMP_Text feedbackText;        // Texto para mostrar mensajes de error o éxito
    public Button registerButton;        // Botón para registrar
    public Button backButton;            // Botón para volver al login

    private void Start()
    {
        // Asigna las funciones a los botones
        registerButton.onClick.AddListener(OnRegisterClicked);

        // Botón de volver al login
        backButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("LoginScene");
        });
    }

    // Lógica al presionar el botón de registrar
    private void OnRegisterClicked()
    {
        string username = usernameInput.text.Trim(); // Elimina espacios en blanco
        string email = emailInput.text.Trim();
        string password = passwordInput.text.Trim();

        // Comprueba que todos los campos estén completos
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            feedbackText.text = "Por favor, completa todos los campos.";
            return;
        }

        feedbackText.text = "Registrando usuario...";
        // Llama al PlayerDataManager para registrar el usuario y maneja la respuesta
        StartCoroutine(PlayerDataManager.Instance.Register(username, email, password, OnRegisterResponse));
    }

    // Maneja la respuesta del servidor tras el registro
    private void OnRegisterResponse(bool success, string message)
    {
        feedbackText.text = message;

        if (success)
        {
            // Espera un momento y luego vuelve al login
            Invoke(nameof(ReturnToLogin), 1.5f);
        }
    }

    // Función que carga la escena de login
    private void ReturnToLogin()
    {
        SceneManager.LoadScene("LoginScene");
    }
}
