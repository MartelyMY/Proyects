using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;

[System.Serializable]
public class CharacterUnlockData
{
    public int id_personaje;
    public string unlocked;
}

[System.Serializable]
public class AchievementData
{
    public int id_logro;
}

[System.Serializable]
public class ScoreData
{
    public int resultado;
    public string fecha_obtencion;
}

[System.Serializable]
public class UserData
{
    public int id_usuario;
    public string nombre;
    public string email;
}

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;

    [Header("User Info")]
    public UserData currentUser;

    [Header("Datos del jugador")]
    public List<CharacterUnlockData> unlockedCharacters = new List<CharacterUnlockData>();
    public List<AchievementData> achievements = new List<AchievementData>();
    public List<ScoreData> scores = new List<ScoreData>();

    [Header("URLs de los scripts PHP")]
    private string baseURL = "http://tu-servidor.com/"; // ⚠️ Cambia por la URL real de tu hosting
    private string loginURL => baseURL + "Login.php";
    private string registerURL => baseURL + "Register.php";
    private string fetchCharactersURL => baseURL + "fetchUnlockedCharacter.php";
    private string fetchAchievementsURL => baseURL + "fetchAchievements.php";
    private string fetchScoresURL => baseURL + "fetchScore.php";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    // 🔹 LOGIN ----------------------------------------------------------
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
                // Guardamos los datos del usuario actual
                currentUser = new UserData
                {
                    id_usuario = data.id_usuario,
                    nombre = data.username,
                    email = data.email
                };

                callback(true, "Login exitoso");
            }
            else callback(false, data.message);
        }
    }

    // 🔹 REGISTER ----------------------------------------------------------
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

    // 🔹 CARGAR DATOS DEL USUARIO -------------------------------------
    public IEnumerator FetchAllPlayerData()
    {
        if (currentUser == null || currentUser.id_usuario == 0)
        {
            Debug.LogError("❌ No hay usuario logueado.");
            yield break;
        }

        yield return FetchUnlockedCharacters();
        yield return FetchAchievements();
        yield return FetchScores();

        Debug.Log($"✅ Datos cargados: {unlockedCharacters.Count} personajes, {achievements.Count} logros, {scores.Count} puntuaciones");
    }

    private IEnumerator FetchUnlockedCharacters()
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", currentUser.id_usuario);

        using (UnityWebRequest www = UnityWebRequest.Post(fetchCharactersURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                string json = "{\"data\":" + www.downloadHandler.text + "}";
                var wrapper = JsonUtility.FromJson<CharacterListWrapper>(json);
                unlockedCharacters = new List<CharacterUnlockData>(wrapper.data);
            }
            else Debug.LogError("Error al obtener personajes: " + www.error);
        }
    }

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
                var wrapper = JsonUtility.FromJson<AchievementListWrapper>(json);
                achievements = new List<AchievementData>(wrapper.data);
            }
            else Debug.LogError("Error al obtener logros: " + www.error);
        }
    }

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

    // 🔹 Clases internas para parsing JSON ---------------------------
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

    [System.Serializable] private class CharacterListWrapper { public CharacterUnlockData[] data; }
    [System.Serializable] private class AchievementListWrapper { public AchievementData[] data; }
    [System.Serializable] private class ScoreListWrapper { public ScoreData[] data; }
}
