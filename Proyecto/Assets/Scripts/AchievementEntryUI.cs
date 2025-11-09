using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Controla la visualización de una entrada individual de logro en la lista.
/// Cada entrada representa a un logro y gestiona el texto, ícono y el clic.
/// </summary>
public class AchievementEntryUI : MonoBehaviour
{
    // Referencia al texto del título del logro mostrado en la UI.
    public TMP_Text titleText;

    // Imagen asociada al logro (normalmente un ícono).
    public Image icon;

    // Botón que permite seleccionar este logro para ver más detalles.
    public Button button;

    // Datos del logro representado en esta entrada.
    private LogroData logro;

    // Indica si el logro está desbloqueado por el jugador.
    private bool unlocked;

    // Referencia al manager que maneja la UI de todos los logros.
    private AchievementUIManager manager;

    /// <summary>
    /// Inicializa la entrada con la información del logro y su estado.
    /// </summary>
    /// <param name="info">Datos completos del logro.</param>
    /// <param name="isUnlocked">Indica si el jugador lo ha obtenido.</param>
    /// <param name="mgr">Manager que controla la vista de detalles.</param>
    public void Setup(LogroData info, bool isUnlocked, AchievementUIManager mgr)
    {
        logro = info;
        unlocked = isUnlocked;
        manager = mgr;

        // Muestra el nombre del logro solo si está desbloqueado.
        // En caso contrario se oculta con "???".
        titleText.text = unlocked ? info.nombre : "???";

        // Si el logro no está desbloqueado, mostrar el icono desactivado.
        // Si está desbloqueado, se muestra normalmente.
        if (!unlocked && icon != null)
            icon.color = new Color(1, 1, 1, 0.2f);
        else if (icon != null)
            icon.color = Color.white;

        // Suscribe la acción del botón para mostrar detalles.
        button.onClick.AddListener(OnClick);
    }

    /// <summary>
    /// Llamado al hacer clic en esta entrada.
    /// Pide al manager que muestre la información detallada del logro.
    /// </summary>
    private void OnClick()
    {
        manager.ShowDetails(logro, unlocked);
    }
}
