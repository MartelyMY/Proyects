using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RegisterUI : MonoBehaviour
{
    [Header("Campos de Registro")]
    public TMP_InputField usernameInput;
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public TMP_Text feedbackText;
    public Button registerButton;
    public Button backButton;

    private void Start()
    {
        registerButton.onClick.AddListener(OnRegisterClicked);
        backButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("LoginScene");
        });
    }

    private void OnRegisterClicked()
    {
        string username = usernameInput.text.Trim();
        string email = emailInput.text.Trim();
        string password = passwordInput.text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            feedbackText.text = "Por favor, completa todos los campos.";
            return;
        }

        feedbackText.text = "Registrando usuario...";
        StartCoroutine(PlayerDataManager.Instance.Register(username, email, password, OnRegisterResponse));
    }

    private void OnRegisterResponse(bool success, string message)
    {
        feedbackText.text = message;

        if (success)
        {
            // Espera un segundo y vuelve al login
            Invoke(nameof(ReturnToLogin), 1.5f);
        }
    }

    private void ReturnToLogin()
    {
        SceneManager.LoadScene("LoginScene");
    }
}
