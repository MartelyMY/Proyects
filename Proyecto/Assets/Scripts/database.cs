using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class DatabaseManager : MonoBehaviour
{
    private string phpScriptURL = "http://tu-servidor.com/databaseconnect.php";

    // Clase para deserializar el JSON
    [System.Serializable]
    public class ScoreEntry
    {
        public string usuario;
        public int puntuacion;
    }

    public void FetchScores()
    {
        StartCoroutine(GetScores());
    }

    IEnumerator GetScores()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(phpScriptURL))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error al conectar: " + webRequest.error);
            }
            else
            {
                string jsonResponse = webRequest.downloadHandler.text;
                Debug.Log("Respuesta recibida: " + jsonResponse);

                // Deserializar el JSON a una lista de objetos ScoreEntry
                ScoreEntry[] scoresArray = JsonUtility.FromJson<ScoreEntry[]>("{\"scores\":" + jsonResponse + "}");

                foreach (ScoreEntry entry in scoresArray)
                {
                    Debug.Log("Usuario: " + entry.usuario + ", Puntuación: " + entry.puntuacion);
                    // Aquí puedes usar los datos para actualizar la interfaz de tu juego
                }
            }
        }
    }
}
