using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

[System.Serializable]
public class LeaderboardEntryData
{
    public string resultado;
    public string fecha_obtencion;
    public string record;
}

public class ScoreUI : MonoBehaviour
{
    public Transform ScoreContainer;
    public GameObject ScoreEntryPrefab;
    public TMP_Text feedbackText;
    public Button backButton;

    private string fetchScoreURL = "http://localhost/Backend/fetchScore.php";

    void Start()
    {
        backButton.onClick.AddListener(() => SceneManager.LoadScene("MenuScene"));
        StartCoroutine(LoadScores());
    }

    IEnumerator LoadScores()
    {
        feedbackText.text = "Cargando puntuaciones...";

        WWWForm form = new WWWForm();
        form.AddField("user_id", PlayerDataManager.Instance.currentUser.id_usuario);

        UnityWebRequest www = UnityWebRequest.Post(fetchScoreURL, form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            feedbackText.text = "Error: " + www.error;
            yield break;
        }

        string json = www.downloadHandler.text;
        if (string.IsNullOrWhiteSpace(json))
        {
            feedbackText.text = "No se recibieron datos del servidor.";
            yield break;
        }

        try
        {
            LeaderboardEntryData[] scores = JsonHelper.FromJson<LeaderboardEntryData>(json);

            feedbackText.text = "";
            foreach (Transform child in ScoreContainer)
                Destroy(child.gameObject);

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
            feedbackText.text = "Error procesando datos: " + ex.Message;
        }
    }
}
