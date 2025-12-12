using UnityEngine;
using TMPro;

/// <summary>
/// Controla la visualización del combo en pantalla.
/// Muestra el número de golpes consecutivos cuando el combo está activo.
/// </summary>
public class ComboUI : MonoBehaviour
{
    public TMP_Text comboText; // Texto de UI donde se muestra el combo

    private void Update()
    {
        // Validaciones previas para evitar errores si no hay texto o manager
        if (comboText == null || ComboManager.Instance == null)
            return;

        int combo = ComboManager.Instance.currentCombo;

        // Mostrar texto solo si hay un combo activo
        if (combo > 0)
        {
            comboText.gameObject.SetActive(true);
            comboText.text = "COMBO: " + combo;
        }
        else
        {
            comboText.gameObject.SetActive(false);
        }
    }
}
