using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla la UI de la sección de logros.
/// Gestiona la lista de logros, sus estados (bloqueados o desbloqueados)
/// y la visualización del panel de detalles.
/// </summary>
public class AchievementUIManager : MonoBehaviour
{
    [Header("Data")]
    // Lista completa de logros cargados desde la base de datos por PlayerDataManager.
    private List<LogroData> logros;

    [Header("Entradas del usuario")]
    // Contenedor donde se instancian las entradas individuales de logros.
    public Transform content;

    // Prefab de cada entrada que representa un logro en la lista.
    public GameObject entryPrefab;

    [Header("Detalle")]
    // Texto del título del logro en el panel de detalles.
    public TMP_Text titleText;

    // Texto de la descripción del logro.
    public TMP_Text descText;

    // Texto del requisito (opcional si existe en tu diseño).
    public TMP_Text requisitoText;

    // Imagen del logro cuando está desbloqueado.
    public Image imagen;

    [Header("Botones")]
    // Botón para volver al menú anterior.
    public Button backButton;

    // Conjunto para consultar rápidamente qué logros están desbloqueados por el usuario.
    private HashSet<int> desbloqueados;

    /// <summary>
    /// Inicialización de la UI de logros:
    /// Obtiene la lista total de logros, carga los del usuario y muestra la lista.
    /// </summary>
    void Start()
    {
        Debug.Log("Logros en PlayerDataManager al abrir UI: " + PlayerDataManager.Instance.achievements.Count);

        // Recupera todos los logros disponibles desde el PlayerDataManager.
        logros = PlayerDataManager.Instance.allLogros;

        // Convierte la lista de logros desbloqueados en un HashSet para búsqueda rápida.
        desbloqueados = new HashSet<int>();
        foreach (var l in PlayerDataManager.Instance.achievements)
            desbloqueados.Add(l.id_logro);

        // Crea visualmente la lista de logros.
        CargarLista();

        // Asigna el evento del botón para volver al menú.
        if (backButton != null)
            backButton.onClick.AddListener(VolverAlMenu);
        else
            Debug.LogError("No asignaste el BackButton en el inspector.");
    }

    /// <summary>
    /// Elimina la lista antigua y genera las entradas de logros,
    /// mostrando correctamente si están desbloqueados o no.
    /// </summary>
    private void CargarLista()
    {
        // Limpia el contenedor eliminando cualquier entrada previa.
        foreach (Transform child in content)
            Destroy(child.gameObject);

        // Recorre cada logro y crea su representación visual.
        foreach (var logro in logros)
        {
            // Comprueba si el usuario lo ha desbloqueado.
            bool unlocked = desbloqueados.Contains(logro.id_logro);

            // Instancia el prefab en la UI.
            GameObject obj = Instantiate(entryPrefab, content);

            // Configura la entrada con los datos correctos.
            obj.GetComponent<AchievementEntryUI>().Setup(logro, unlocked, this);
        }
    }

    /// <summary>
    /// Muestra en el panel lateral la información detallada del logro seleccionado.
    /// Si el logro no está desbloqueado, se oculta la información verdadera.
    /// </summary>
    /// <param name="logro">Datos del logro seleccionado.</param>
    /// <param name="unlocked">Indica si está desbloqueado.</param>
    public void ShowDetails(LogroData logro, bool unlocked)
    {
        // Muestra el nombre o "???" dependiendo del estado.
        titleText.text = unlocked ? logro.nombre : "???";

        // Muestra descripción real solo si está desbloqueado.
        descText.text = unlocked ? logro.descripcion : "Debes desbloquear este logro.";

        // Controla la visibilidad de la imagen si existe.
        if (imagen != null)
        {
            imagen.gameObject.SetActive(unlocked);
        }
    }

    /// <summary>
    /// Carga la escena del menú principal.
    /// </summary>
    private void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
