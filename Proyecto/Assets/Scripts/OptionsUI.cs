using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OptionsUI : MonoBehaviour
{
    // Slider para controlar el volumen del juego
    public Slider volumeSlider;

    // Botón para volver al menú principal
    public Button backButton;

    // Botón para mostrar opciones de controles (no implementado aquí)
    public Button controlsButton;

    private void Start()
    {
        // Cargar el volumen guardado en PlayerPrefs, 1f por defecto si no existe
        float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);
        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;

        // Asignar el listener para cuando el slider cambie
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        // Asignar la acción al botón de volver
        backButton.onClick.AddListener(OnBackButton);

        // Asignar laacción al botón de controles
        controlsButton.onClick.AddListener(OnControlButton);
    }

    // Se ejecuta cuando se cambia el valor del slider de volumen
    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;           // Cambia el volumen global
        PlayerPrefs.SetFloat("GameVolume", value); // Guarda el valor en PlayerPrefs
    }

    // Se ejecuta al presionar el botón de volver al menú
    public void OnBackButton()
    {
        Debug.Log("Volviendo al menú...");
        SceneManager.LoadScene("MenuScene"); // Carga la escena del menú principal
    }

    public void OnControlButton()
    {
        SceneManager.LoadScene("ControlsScene"); // Carga la escena del menú principal
    }
}
