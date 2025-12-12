using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Gestiona el desbloqueo de logros del juego y su envío al servidor.
/// Implementado como singleton para persistir entre escenas y evitar duplicados.
/// </summary>
public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance;

    [Header("Configuración del backend")]
    public string unlockURL = "http://localhost/Backend/unlockAchievement.php";

    // Cache local de logros desbloqueados para evitar envíos duplicados
    private HashSet<int> unlockedCache = new HashSet<int>();

    private void Awake()
    {
        // Implementación del patrón singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persiste entre escenas
        }
        else
        {
            Destroy(gameObject); // Evita instancias duplicadas
        }
    }

    /// <summary>
    /// Desbloquea un logro dado su ID.
    /// Verifica usuario logueado y evita envíos duplicados.
    /// </summary>
    /// <param name="logroId">ID del logro a desbloquear</param>
    public void Unlock(int logroId)
    {
        // Comprobación de usuario válido
        if (PlayerDataManager.Instance == null || PlayerDataManager.Instance.currentUser == null)
        {
            Debug.Log("Logro ignorado: no hay usuario logueado (" + logroId + ")");
            return;
        }

        // Evitar enviar el mismo logro más de una vez
        if (unlockedCache.Contains(logroId))
            return;

        // Agregar a cache y enviar al servidor
        unlockedCache.Add(logroId);
        StartCoroutine(SendAchievement(logroId));
    }

    /// <summary>
    /// Corrutina que envía el logro desbloqueado al backend.
    /// </summary>
    /// <param name="logroId">ID del logro a enviar</param>
    /// <returns></returns>
    private IEnumerator SendAchievement(int logroId)
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", PlayerDataManager.Instance.currentUser.id_usuario);
        form.AddField("logro_id", logroId);

        using (UnityWebRequest www = UnityWebRequest.Post(unlockURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Logro enviado: " + logroId + " -> " + www.downloadHandler.text);
            }
            else
            {
                Debug.LogError("Error enviando logro " + logroId + ": " + www.error);
            }
        }
    }
}
