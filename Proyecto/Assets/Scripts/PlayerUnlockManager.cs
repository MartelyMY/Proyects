using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class PlayerUnlockManager : MonoBehaviour
{
    [Header("PHP URLs")]
    [SerializeField] private string unlockCharacterURL = "http://tu-servidor.com/unlockCharacter.php"; // URL del PHP para desbloquear personajes
    [SerializeField] private string unlockAchievementURL = "http://tu-servidor.com/unlockAchievement.php"; // URL del PHP para desbloquear logros

    /// <summary>
    /// Envía una solicitud al servidor para desbloquear un personaje para el jugador actual.
    /// </summary>
    /// <param name="characterId">ID del personaje a desbloquear</param>
    /// <param name="callback">Callback que devuelve true si fue exitoso, false si hubo error</param>
    public IEnumerator UnlockCharacter(int characterId, System.Action<bool> callback)
    {
        // Crear formulario con datos
        WWWForm form = new WWWForm();
        form.AddField("user_id", CurrentPlayer.id); // ID del jugador actual
        form.AddField("character_id", characterId); // ID del personaje
        form.AddField("unlocked", "S"); // Valor que indica desbloqueado

        // Enviar solicitud POST al PHP
        using (UnityWebRequest www = UnityWebRequest.Post(unlockCharacterURL, form))
        {
            yield return www.SendWebRequest(); // Espera la respuesta

            if (www.result != UnityWebRequest.Result.Success)
                callback(false); // Error en la conexión
            else
                callback(true); // Desbloqueo exitoso
        }
    }

    /// <summary>
    /// Envía una solicitud al servidor para desbloquear un logro para el jugador actual.
    /// </summary>
    /// <param name="achievementId">ID del logro a desbloquear</param>
    /// <param name="callback">Callback que devuelve true si fue exitoso, false si hubo error</param>
    public IEnumerator UnlockAchievement(int achievementId, System.Action<bool> callback)
    {
        // Crear formulario con datos
        WWWForm form = new WWWForm();
        form.AddField("user_id", CurrentPlayer.id); // ID del jugador actual
        form.AddField("logro_id", achievementId); // ID del logro

        // Enviar solicitud POST al PHP
        using (UnityWebRequest www = UnityWebRequest.Post(unlockAchievementURL, form))
        {
            yield return www.SendWebRequest(); // Espera la respuesta

            // Devuelve true si la solicitud fue exitosa
            callback(www.result == UnityWebRequest.Result.Success);
        }
    }
}
