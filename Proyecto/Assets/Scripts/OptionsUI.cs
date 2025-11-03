using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OptionsUI : MonoBehaviour
{
    public Slider volumeSlider;
    public Button backButton;
    public Button controlsButton;
    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);
        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        backButton.onClick.AddListener(OnBackButton);
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("GameVolume", value);
    }

    public void OnBackButton()
    {
        Debug.Log("Volviendo al menú...");
        SceneManager.LoadScene("MenuScene");
    }
}
