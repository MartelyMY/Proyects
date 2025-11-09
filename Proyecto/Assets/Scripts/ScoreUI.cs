using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

/// <summary>
/// Datos de cada entrada en el leaderboard
/// </summary>
[System.Serializable]
public class LeaderboardEntryData
{
    public string resultado;        // Puntuación obtenida
    public string fecha_obtencion;  // Fecha en que se obtuvo la puntuación
    public string record;           // "S" si es récord, "N" si no
}

/// <summary>
/// Muestra la UI de puntuaciones del jugador y carga los datos desde el servidor.
/// </summary>
public class ScoreUI : MonoBehaviour
{
    [Header("UI")]
    public Transform ScoreContainer;        // Contenedor de las entradas de puntuación
    public GameObject ScoreEntryPrefab;     // Prefab de cada entrada
    public TMP_Text feedbackText;           // Texto de feedback (cargando/error)
    public Button backButton;               // Botón para volver al menú

    private string fetchScoreURL = "http://localhost/Backend/fetchScore.php"; // URL para obtener puntuaciones

    private void Start()
    {
        // Configura el botón de volver al menú
        backButton.onClick.AddListener(() => SceneManager.LoadScene("MenuScene"));

        // Comienza la carga de puntuaciones
        StartCoroutine(LoadScores());
    }

    /// <summary>
    /// Carga las puntuaciones del jugador desde el servidor y las muestra en la UI.
    /// </summary>
    private IEnumerator LoadScores()
    {
        feedbackText.text = "Cargando puntuaciones...";

        // Preparar formulario con el ID del usuario actual
        WWWForm form = new WWWForm();
        form.AddField("user_id", PlayerDataManager.Instance.currentUser.id_usuario);

        // Enviar petición POST
        UnityWebRequest www = UnityWebRequest.Post(fetchScoreURL, form);
        yield return www.SendWebRequest();

        // Manejo de errores de conexión
        if (www.result != UnityWebRequest.Result.Success)
        {
            feedbackText.text = "Error: " + www.error;
            yield break;
        }

        string json = www.downloadHandler.text;

        // Comprobar si se recibieron datos
        if (string.IsNullOrWhiteSpace(json))
        {
            feedbackText.text = "No se recibieron datos del servidor.";
            yield break;
        }

        try
        {
            // Parsear el JSON recibido
            LeaderboardEntryData[] scores = JsonHelper.FromJson<LeaderboardEntryData>(json);

            feedbackText.text = ""; // limpiar feedback

            // Limpiar entradas previas
            foreach (Transform child in ScoreContainer)
                Destroy(child.gameObject);

            // Mostrar cada puntuación en la UI
            int i = 1;
            foreach (var s in scores)
            {
                GameObject entry = Instantiate(ScoreEntryPrefab, ScoreContainer);
                entry.GetComponentInChildren<TMP_Text>().text =
                    $"{i}. {PlayerDataManager.Instance.currentUser.nombre} - {s.resultado} puntos ({s.fecha_obtencion})" +
                    (s.record == "S" ? " RECORD" : "");
                i++;
            }
        }
        catch (System.Exception ex)
        {
            // Captura errores de parseo o instanciación de UI
            feedbackText.text = "Error procesando datos: " + ex.Message;
        }
    }
}
