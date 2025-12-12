using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Inicializa los jugadores en la escena, configurando spawn, HUD y ataques.
/// También asigna la IA a los enemigos en modo Arena.
/// </summary>
public class BattleInitializer : MonoBehaviour
{
    [Header("Spawns")]
    public Transform spawnP1;   // Posición de spawn del jugador 1
    public Transform spawnP2;   // Posición de spawn del jugador 2 / enemigo

    [Header("HUD")]
    public Image hudP1Barra;    // Barra de vida del jugador 1
    public Image hudP2Barra;    // Barra de vida del jugador 2 / enemigo

    public bool isArenaMode = false;  // Indica si se está en modo Arena

    [Header("Prefabs")]
    public List<CharacterPrefabEntry> characterPrefabs; // Lista de prefabs disponibles para los personajes

    /// <summary>
    /// Método de inicialización al comenzar la escena.
    /// </summary>
    public void Start()
    {
        // Leer si estamos en modo Arena desde MatchSettings
        isArenaMode = MatchSettings.isArenaMode;

        // Spawn de los jugadores según MatchSettings
        SpawnPlayer(MatchSettings.P1character, spawnP1, true);
        SpawnPlayer(MatchSettings.P2character, spawnP2, false);

        // Desbloquea logro de inicio de partida
        AchievementManager.Instance.Unlock(1);
    }

    /// <summary>
    /// Instancia y configura un jugador en la escena.
    /// </summary>
    /// <param name="characterId">ID del personaje a instanciar</param>
    /// <param name="spawnPos">Transform de spawn</param>
    /// <param name="isPlayer1">Indica si es el jugador 1 o enemigo</param>
    void SpawnPlayer(int characterId, Transform spawnPos, bool isPlayer1)
    {
        // Buscar prefab correspondiente al ID
        var entry = characterPrefabs.Find(c => c.id == characterId);
        if (entry == null || entry.prefab == null)
        {
            Debug.LogError("Prefab no encontrado para id " + characterId);
            return;
        }

        // Instanciar prefab en la posición indicada
        GameObject player = Instantiate(entry.prefab, spawnPos.position, Quaternion.identity);

        // Asignar tag y layer según el jugador
        player.tag = isPlayer1 ? "Player1" : "Player2";
        int layer = isPlayer1 ? LayerMask.NameToLayer("Player1") : LayerMask.NameToLayer("Player2");
        player.layer = layer;

        // Asignar layer a todos los hijos
        foreach (Transform t in player.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;

        // Asignar layer a todos los colliders hijos
        Collider2D[] allColliders = player.GetComponentsInChildren<Collider2D>(true);
        foreach (var c in allColliders)
            c.gameObject.layer = layer;

        // Obtener PlayerController del prefab
        var controller = player.GetComponent<PlayerController>();
        if (controller == null)
        {
            Debug.LogError("Player prefab no tiene PlayerController!");
            return;
        }

        // Configuración de PlayerController
        controller.isPlayer1 = isPlayer1;
        controller.healthBar = isPlayer1 ? hudP1Barra : hudP2Barra;

        // Configurar targetLayer de los ataques para apuntar al enemigo correcto
        if (controller.characterData != null)
        {
            if (controller.characterData.basicAttack != null)
                controller.characterData.basicAttack.targetLayer =
                    1 << LayerMask.NameToLayer(isPlayer1 ? "Player2" : "Player1");

            if (controller.characterData.specialAttack != null)
                controller.characterData.specialAttack.targetLayer =
                    1 << LayerMask.NameToLayer(isPlayer1 ? "Player2" : "Player1");
        }

        // Agregar IA solo a enemigos en modo Arena
        if (isArenaMode && !isPlayer1)
            player.AddComponent<AIController>();

        // Asegurar que el attackOrigin esté delante del personaje
        if (controller.attackOrigin != null)
        {
            Vector3 pos = controller.attackOrigin.localPosition;
            controller.attackOrigin.localPosition = new Vector3(Mathf.Abs(pos.x) * (controller.facingRight ? 1f : -1f), pos.y, pos.z);
        }
    }
}

/// <summary>
/// Clase serializable para mapear IDs de personajes a sus prefabs.
/// </summary>
[System.Serializable]
public class CharacterPrefabEntry
{
    public int id;           // ID del personaje
    public GameObject prefab; // Prefab del personaje
}
