using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private string saveScoreURL = "http://tu-servidor.com/saveScore.php";

    public IEnumerator SaveScore(int score, Action<bool, bool> callback)
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        WWWForm form = new WWWForm();
        form.AddField("user_id", CurrentPlayer.id);
        form.AddField("score", score);
        form.AddField("date", date);

        using (UnityWebRequest www = UnityWebRequest.Post(saveScoreURL, form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
                callback(false, false);
            else
            {
                var response = JsonUtility.FromJson<ScoreResponse>(www.downloadHandler.text);
                bool isRecord = response.record == "S";
                callback(true, isRecord);
            }
        }
    }

    [System.Serializable]
    public class ScoreResponse
    {
        public bool success;
        public string record;
    }
}
