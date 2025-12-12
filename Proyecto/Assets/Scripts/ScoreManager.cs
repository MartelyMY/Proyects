using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System;

/// <summary>
/// Gestiona el guardado de puntuaciones del jugador en el servidor.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [SerializeField] private string saveScoreURL = "http://localhost/Backend/saveScore.php"; // URL del PHP que guarda la puntuación

    /// <summary>
    /// Envía la puntuación del jugador al servidor.
    /// </summary>
    /// <param name="score">Puntuación obtenida</param>
    /// <param name="callback">Callback con dos booleanos: 
    ///     - éxito de la conexión
    ///     - si la puntuación es récord</param>
    public IEnumerator SaveScore(int score, Action<bool, bool> callback)
    {
        if (PlayerDataManager.Instance.currentUser == null ||
            PlayerDataManager.Instance.currentUser.id_usuario == 0)
        {
            Debug.Log("Invitado → no se guarda score");
            callback?.Invoke(false, false);
            yield break;
        }

        // Formato de fecha actual
        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        // Crea formulario con los datos a enviar
        WWWForm form = new WWWForm();
        form.AddField("user_id", PlayerDataManager.Instance.currentUser.id_usuario);

        form.AddField("score", score);
        form.AddField("date", date);

        // Enviar datos usando POST
        using (UnityWebRequest www = UnityWebRequest.Post(saveScoreURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                // Error de conexión
                callback(false, false);
            }
            else
            {
                try
                {
                    var response = JsonUtility.FromJson<ScoreResponse>(www.downloadHandler.text);
                    bool isRecord = response != null && response.record == "S";
                    callback(true, isRecord);
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning("ScoreManager: respuesta JSON inválida: " + www.downloadHandler.text + " / " + ex.Message);
                    callback(false, false);
                }
            }
        }
    }

    /// <summary>
    /// Clase para parsear la respuesta del servidor al guardar la puntuación.
    /// </summary>
    [System.Serializable]
    public class ScoreResponse
    {
        public bool success; // Éxito de la operación
        public string record; // "S" si es récord, "N" si no
    }
}
