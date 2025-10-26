using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class PlayerUnlockManager : MonoBehaviour
{
    [Header("PHP URLs")]
    [SerializeField] private string unlockCharacterURL = "http://tu-servidor.com/unlockCharacter.php";
    [SerializeField] private string unlockAchievementURL = "http://tu-servidor.com/unlockAchievement.php";

    public IEnumerator UnlockCharacter(int characterId, System.Action<bool> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", CurrentPlayer.id);
        form.AddField("character_id", characterId);
        form.AddField("unlocked", "S");

        using (UnityWebRequest www = UnityWebRequest.Post(unlockCharacterURL, form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
                callback(false);
            else
                callback(true);
        }
    }

    public IEnumerator UnlockAchievement(int achievementId, System.Action<bool> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", CurrentPlayer.id);
        form.AddField("logro_id", achievementId);

        using (UnityWebRequest www = UnityWebRequest.Post(unlockAchievementURL, form))
        {
            yield return www.SendWebRequest();
            callback(www.result == UnityWebRequest.Result.Success);
        }
    }
}
