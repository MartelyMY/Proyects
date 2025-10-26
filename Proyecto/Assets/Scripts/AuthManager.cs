using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class AuthManager : MonoBehaviour
{
    [Header("PHP URLs")]
    [SerializeField] private string registerURL = "http://tu-servidor.com/Register.php";
    [SerializeField] private string loginURL = "http://tu-servidor.com/Login.php";

    public IEnumerator Register(string username, string email, string password, System.Action<bool, string> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("username", username);
        form.AddField("email", email);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(registerURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
                callback(false, "Error de conexión: " + www.error);
            else
            {
                var response = JsonUtility.FromJson<AuthResponse>(www.downloadHandler.text);
                callback(response.success, response.message);
            }
        }
    }

    public IEnumerator Login(string username, string password, System.Action<bool, string> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("username", username);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(loginURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
                callback(false, "Error de conexión: " + www.error);
            else
            {
                var response = JsonUtility.FromJson<LoginResponse>(www.downloadHandler.text);
                if (response.success)
                {
                    CurrentPlayer.id = response.user.id;
                    CurrentPlayer.username = response.user.username;
                    CurrentPlayer.email = response.user.email;
                }
                callback(response.success, response.message);
            }
        }
    }

    [System.Serializable]
    public class AuthResponse
    {
        public bool success;
        public string message;
    }

    [System.Serializable]
    public class LoginResponse
    {
        public bool success;
        public string message;
        public UserData user;
    }

    [System.Serializable]
    public class UserData
    {
        public int id;
        public string username;
        public string email;
    }
}
