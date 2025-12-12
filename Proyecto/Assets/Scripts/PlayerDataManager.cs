using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;

#region Datos serializables
// Datos de personajes desbloqueados por el jugador
[System.Serializable]
public class CharacterUnlockData
{
    public int id_personaje;
    public string unlocked; // Normalmente "S" o "N"
}

// Datos de logros desbloqueados por el jugador
[System.Serializable]
public class AchievementData
{
    public int id_logro;
}

// Datos de puntuaciones del jugador
[System.Serializable]
public class ScoreData
{
    public int resultado;
    public string fecha_obtencion;
}

// Datos básicos del usuario
[System.Serializable]
public class UserData
{
    public int id_usuario;
    public string nombre;
    public string email;
}

// Datos de los logros disponibles en el juego
[System.Serializable]
public class LogroData
{
    public int id_logro;
    public string nombre;
    public string descripcion;
    public string activo; // "S" para activo, puede eliminarse si no es relevante
    public string imagen; // URL o nombre de recurso
}
#endregion

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance; // Singleton para acceso global

    [Header("User Info")]
    public UserData currentUser; // Usuario actual logueado

    [Header("Datos del jugador")]
    public List<CharacterUnlockData> unlockedCharacters = new List<CharacterUnlockData>(); // Personajes desbloqueados
    public List<AchievementData> achievements = new List<AchievementData>(); // Logros desbloqueados
    public List<ScoreData> scores = new List<ScoreData>(); // Puntuaciones del jugador
    public List<LogroData> allLogros = new List<LogroData>(); // Todos los logros disponibles

    [Header("URLs de los scripts PHP")]
    private string baseURL = "http://localhost/Backend/";
    private string loginURL => baseURL + "login.php";
    private string registerURL => baseURL + "register.php";
    private string fetchCharactersURL => baseURL + "fetchUnlockedCharacters.php";
    private string fetchAchievementsURL => baseURL + "fetchAchievements.php";
    private string fetchScoresURL => baseURL + "fetchScore.php";
    private string fetchAllLogrosURL => baseURL + "fetchLogros.php";

    private void Awake()
    {
        // Configurar Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // No destruir entre escenas
        }
        else Destroy(gameObject);
    }

    #region Login y Registro
    // Login del usuario
    public IEnumerator Login(string username, string password, Action<bool, string> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("username", username);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(loginURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                callback(false, "Error de conexión: " + www.error);
                yield break;
            }

            string response = www.downloadHandler.text;
            Debug.Log("Respuesta login: " + response);

            var data = JsonUtility.FromJson<LoginResponse>(response);

            if (data.success)
            {
                // Guardar datos del usuario actual
                currentUser = new UserData
                {
                    id_usuario = data.id_usuario,
                    nombre = data.username,
                    email = data.email
                };

                callback(true, "Login exitoso");
                AchievementManager.Instance.Unlock(2);
            }
            else callback(false, data.message);
        }
    }

    // Registro de usuario
    public IEnumerator Register(string username, string email, string password, Action<bool, string> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("username", username);
        form.AddField("email", email);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(registerURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                callback(false, "Error de conexión: " + www.error);
                yield break;
            }

            string response = www.downloadHandler.text;
            Debug.Log("Respuesta registro: " + response);

            var data = JsonUtility.FromJson<ServerResponse>(response);
            callback(data.success, data.message);
        }
    }
    #endregion

    #region Carga de datos del jugador
    // Cargar todos los datos del jugador
    public IEnumerator FetchAllPlayerData()
    {
        if (currentUser == null || currentUser.id_usuario == 0)
        {
            Debug.LogError("No hay usuario logueado.");
            yield break;
        }

        // Llamar a todas las funciones de carga
        yield return FetchUnlockedCharacters();
        yield return FetchAchievements();
        yield return FetchScores();
        yield return FetchAllLogros();

        Debug.Log($"Datos cargados: {unlockedCharacters.Count} personajes, {achievements.Count} logros, {scores.Count} puntuaciones");
    }

    // Cargar personajes desbloqueados
    private IEnumerator FetchUnlockedCharacters()
    {

        if (currentUser == null || currentUser.id_usuario == 0)
        {
            Debug.LogError("Usuario no logueado. No se puede cargar personajes.");
            yield break;
        }

        WWWForm form = new WWWForm();
        form.AddField("user_id", PlayerDataManager.Instance.currentUser.id_usuario);

        using (UnityWebRequest www = UnityWebRequest.Post(fetchCharactersURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                var response = JsonUtility.FromJson<CharacterFetchResponse>(www.downloadHandler.text);

                if (response.success && response.characters != null)
                {
                    unlockedCharacters = new List<CharacterUnlockData>(response.characters);
                }
                else
                {
                    Debug.LogError("JSON inválido: " + www.downloadHandler.text);
                }

            }
            else Debug.LogError("Error al obtener personajes: " + www.error);
        }
    }

    // Cargar logros desbloqueados
    private IEnumerator FetchAchievements()
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", currentUser.id_usuario);

        using (UnityWebRequest www = UnityWebRequest.Post(fetchAchievementsURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = "{\"data\":" + www.downloadHandler.text + "}";
                Debug.Log("JSON logros recibido: " + json);
                var wrapper = JsonUtility.FromJson<AchievementListWrapper>(json);
                achievements = new List<AchievementData>(wrapper.data);
                Debug.Log("Logros parseados: " + achievements.Count);
            }
            else Debug.LogError("Error al obtener logros: " + www.error);
        }
    }

    // Cargar puntuaciones del jugador
    private IEnumerator FetchScores()
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", currentUser.id_usuario);

        using (UnityWebRequest www = UnityWebRequest.Post(fetchScoresURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = "{\"data\":" + www.downloadHandler.text + "}";
                var wrapper = JsonUtility.FromJson<ScoreListWrapper>(json);
                scores = new List<ScoreData>(wrapper.data);
            }
            else Debug.LogError("Error al obtener puntuaciones: " + www.error);
        }
    }

    // Cargar todos los logros disponibles
    private IEnumerator FetchAllLogros()
    {
        using (UnityWebRequest www = UnityWebRequest.Get(fetchAllLogrosURL))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error al obtener lista completa de logros: " + www.error);
                yield break;
            }

            string json = "{\"data\":" + www.downloadHandler.text + "}";
            Debug.Log("JSON TODOS los logros: " + json);

            var wrapper = JsonUtility.FromJson<LogroListWrapper>(json);
            allLogros = new List<LogroData>(wrapper.data);

            Debug.Log("Logros totales parseados: " + allLogros.Count);
        }
    }
    #endregion

    #region Wrappers para JsonUtility
    [System.Serializable]
    private class LogroListWrapper { public LogroData[] data; }
    [System.Serializable] private class CharacterListWrapper { public CharacterUnlockData[] data; }
    [System.Serializable] private class AchievementListWrapper { public AchievementData[] data; }
    [System.Serializable] private class ScoreListWrapper { public ScoreData[] data; }
    #endregion

    #region Clases de respuesta del servidor
    [System.Serializable]
    private class ServerResponse
    {
        public bool success;
        public string message;
    }

    [System.Serializable]
    private class LoginResponse
    {
        public bool success;
        public string message;
        public int id_usuario;
        public string username;
        public string email;
    }
    
    [Serializable]
    private class CharacterFetchResponse
    {
        public bool success;
        public string message;
        public CharacterUnlockData[] characters;
    }

    #endregion
}
