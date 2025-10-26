using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoginUI : MonoBehaviour
{
    [Header("Campos de Login")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_Text feedbackText;
    public Button loginButton;

    private void Start()
    {
        loginButton.onClick.AddListener(OnLoginClicked);
    }

    private void OnLoginClicked()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            feedbackText.text = "Por favor, completa todos los campos.";
            return;
        }

        feedbackText.text = "Iniciando sesión...";
        StartCoroutine(PlayerDataManager.Instance.Login(username, password, OnLoginResponse));
    }

    private void OnLoginResponse(bool success, string message)
{
    feedbackText.text = message;

    if (success)
    {
        // Cargar datos del jugador
        StartCoroutine(LoadPlayerDataAndGoToMenu());
    }
}

private IEnumerator LoadPlayerDataAndGoToMenu()
{
    yield return PlayerDataManager.Instance.FetchAllPlayerData();
    SceneManager.LoadScene("MenuScene");
}

}
