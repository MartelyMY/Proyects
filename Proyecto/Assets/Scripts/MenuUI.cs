using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuUI : MonoBehaviour
{
    [Header("Botones del menú")]
    public Button loginButton;
    public Button jugarButton;
    public Button arenaButton;
    public Button clasificacionesButton;
    public Button logrosButton;
    public Button opcionesButton;
    [Header("Texto del usuario")]
    public TMP_Text userNameText;

    private void Start()
    {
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

        MostrarUsuario();
    }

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
}

