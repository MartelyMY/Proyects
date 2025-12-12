using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System;

/// <summary>
/// Controla la interfaz de selección de personajes.
/// Permite seleccionar personajes para P1 y P2, manejar desbloqueos, 
/// actualizar la UI con iconos y nombres, y comenzar la partida.
/// </summary>
public class CharacterSelectUI : MonoBehaviour
{
    [Header("UI")]
    public Transform gridCharacters;           // Contenedor de botones de personajes
    public GameObject characterButtonPrefab;   // Prefab de cada botón de personaje
    public Image p1Icon;                       // Icono seleccionado de P1
    public TMP_Text p1Name;                     // Nombre seleccionado de P1
    public Image p2Icon;                       // Icono seleccionado de P2
    public TMP_Text p2Name;                     // Nombre seleccionado de P2
    public Button confirmButton;               // Botón para confirmar selección

    [Header("Config")]  
    public bool arenaMode = false;             // True si se viene del modo CPU  

    private int selectedP1 = -1;               // ID del personaje seleccionado por P1
    private int selectedP2 = -1;               // ID del personaje seleccionado por P2

    private List<CharacterSelectEntry> characterList = new List<CharacterSelectEntry>();  // Lista de personajes disponibles
    private Dictionary<int, bool> unlockedCharacters = new Dictionary<int, bool>();      // Diccionario de personajes desbloqueados

    private void Start()  
    {  
        arenaMode = MatchSettings.isArenaMode;  
        confirmButton.interactable = false;  

        // Configuración de modo invitado si no hay usuario logueado
        if (PlayerDataManager.Instance.currentUser == null || PlayerDataManager.Instance.currentUser.id_usuario == 0)  
        {  
            Debug.Log("Modo invitado activado");  
            SetupGuestCharacters();  
        }  
        else  
        {  
            StartCoroutine(LoadCharacterInfo());  
        }  
    }  

    /// <summary>
    /// Configura personajes por defecto para modo invitado.
    /// </summary>
    private void SetupGuestCharacters()  
    {  
        characterList = new List<CharacterSelectEntry>()  
        {  
            new CharacterSelectEntry{ id_personaje = 1, nombre="Ciberman", tipo="Normal", unlocked="S" },  
            new CharacterSelectEntry{ id_personaje = 2, nombre="Bastionily", tipo="Normal", unlocked="S" },  
        };  

        // Marcar todos como desbloqueados
        unlockedCharacters = new Dictionary<int, bool>();  
        foreach (var c in characterList)  
            unlockedCharacters[c.id_personaje] = true;  

        GenerateButtons();  
    }  

    [System.Serializable]
    private class CharacterFetchResponse
    {
        public bool success;
        public CharacterSelectEntry[] characters;
        public string message; // mensaje opcional del servidor
    }

    /// <summary>
    /// Carga la información de los personajes desbloqueados desde la base de datos.
    /// </summary>
    private IEnumerator LoadCharacterInfo()
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", PlayerDataManager.Instance.currentUser.id_usuario);

        using (UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequest.Post("http://localhost/Backend/fetchUnlockedCharacters.php", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error en DB: " + www.error);
                yield break;
            }

            string jsonText = www.downloadHandler.text;
            Debug.Log("JSON recibido: " + jsonText);

            CharacterFetchResponse response = null;
            try
            {
                response = JsonUtility.FromJson<CharacterFetchResponse>(jsonText);
            }
            catch (Exception ex)
            {
                Debug.LogError("Error parseando JSON: " + ex.Message);
                yield break;
            }

            if (response == null || !response.success || response.characters == null)
            {
                Debug.LogError("Respuesta inválida del servidor o success=false. JSON: " + jsonText);
                yield break;
            }

            characterList = new List<CharacterSelectEntry>(response.characters);

            // Inicializar unlockedCharacters según la respuesta del servidor
            unlockedCharacters = new Dictionary<int, bool>();
            foreach (var c in characterList)
                unlockedCharacters[c.id_personaje] = !string.IsNullOrEmpty(c.unlocked) && c.unlocked == "S";

            GenerateButtons();
        }
    }

    /// <summary>
    /// Genera los botones de selección de personajes en la UI.
    /// </summary>
    private void GenerateButtons()  
    {  
        foreach (Transform child in gridCharacters) Destroy(child.gameObject);  

        foreach (var c in characterList)  
        {  
            GameObject obj = Instantiate(characterButtonPrefab, gridCharacters);  
            CharacterButton btn = obj.GetComponent<CharacterButton>();  

            btn.characterId = c.id_personaje;  
            btn.characterName = c.nombre;  

            // Cargar sprite usando nombre del personaje
            string spriteName = c.nombre;
            Sprite sprite = null;

            if (!string.IsNullOrEmpty(spriteName))
                sprite = Resources.Load<Sprite>("CharacterIcons/" + spriteName);

            // Fallback a DefaultIcon si no se encuentra el sprite
            if (sprite == null)
            {
                Debug.LogWarning("Sprite no encontrado: " + spriteName + " (id: " + c.id_personaje + ")");
                sprite = Resources.Load<Sprite>("CharacterIcons/DefaultIcon");
            }

            btn.icon.sprite = sprite;
            btn.icon.gameObject.SetActive(true);
            Color cc = btn.icon.color;
            btn.icon.color = new Color(cc.r, cc.g, cc.b, 1f);

            // Si el personaje está bloqueado
            if (!unlockedCharacters.ContainsKey(c.id_personaje) || !unlockedCharacters[c.id_personaje])  
                btn.SetLocked();  

            btn.onSelect = OnCharacterSelected;  
        }  
    }  

    /// <summary>
    /// Evento llamado al seleccionar un personaje.
    /// Actualiza iconos, nombres y habilita el botón de confirmar.
    /// </summary>
    private void OnCharacterSelected(int characterId, string name, Sprite icon)
    {
        Sprite finalIcon = icon;
        if (finalIcon == null)
            finalIcon = Resources.Load<Sprite>("CharacterIcons/" + name);

        if (selectedP1 == -1)
        {
            selectedP1 = characterId;

            if (p1Icon != null)
            {
                p1Icon.gameObject.SetActive(true);
                p1Icon.sprite = finalIcon;
                Color c = p1Icon.color;
                p1Icon.color = new Color(c.r, c.g, c.b, 1f);
            }

            if (p1Name != null) p1Name.text = name;

            if (arenaMode)
            {
                selectedP2 = characterId;
                if (p2Icon != null)
                {
                    p2Icon.gameObject.SetActive(true);
                    p2Icon.sprite = finalIcon;
                    Color c2 = p2Icon.color;
                    p2Icon.color = new Color(c2.r, c2.g, c2.b, 1f);
                }
                if (p2Name != null) p2Name.text = name;
            }
        }
        else if (selectedP2 == -1)
        {
            selectedP2 = characterId;
            if (p2Icon != null)
            {
                p2Icon.gameObject.SetActive(true);
                p2Icon.sprite = finalIcon;
                Color c2 = p2Icon.color;
                p2Icon.color = new Color(c2.r, c2.g, c2.b, 1f);
            }
            if (p2Name != null) p2Name.text = name;
        }

        if (selectedP1 != -1 && selectedP2 != -1)
        {
            confirmButton.interactable = true;
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(StartMatch);
        }
    }

    /// <summary>
    /// Regresa al menú principal.
    /// </summary>
    public void GoBackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }

    /// <summary>
    /// Inicia la partida con los personajes seleccionados.
    /// </summary>
    private void StartMatch()  
    {  
        MatchSettings.P1character = selectedP1;  
        MatchSettings.P2character = selectedP2;  

        SceneManager.LoadScene(arenaMode ? "ArenaScene" : "GameScene");  
    }  

    [System.Serializable]
    private class CharacterListWrapper
    {
        public bool success;
        public CharacterSelectEntry[] characters;
    }

    [System.Serializable]
    public class CharacterSelectEntry
    {
        public int id_personaje;
        public string nombre;
        public string tipo;
        public string unlocked;
    }
}
