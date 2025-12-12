using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Se encarga de inicializar los personajes en la escena del boss.
/// Instancia al jugador y al boss, asigna HUDs, tags, layers y AI si corresponde.
/// </summary>
public class BossInitializer : MonoBehaviour
{
    [Header("Spawns")]
    public Transform p1Spawn; // Punto de spawn del jugador
    public Transform bossSpawn; // Punto de spawn del boss

    [Header("HUD")]
    public Image p1Hud; // Barra de vida del jugador
    public Image bossHud; // Barra de vida del boss

    [Header("Prefabs")]
    public List<CharacterPrefabEntry> characterPrefabs; // Lista de prefabs de personajes disponibles

    private void Start()
    {
        // Obtener IDs desde BossData
        int p1 = BossData.P1;     // ID del jugador asignado antes de cargar escena
        int boss = BossData.Boss; // ID del boss (normalmente 11)

        Debug.Log($"BOSS SCENE: P1={p1} BOSS={boss}");

        // Instanciar ambos personajes
        SpawnPlayer(p1, p1Spawn, true);
        SpawnPlayer(boss, bossSpawn, false);
    }

    /// <summary>
    /// Instancia un personaje en la escena, asignando tag, layer, HUD y AI si corresponde.
    /// </summary>
    /// <param name="id">ID del personaje a instanciar</param>
    /// <param name="spawnPoint">Transform donde se generará</param>
    /// <param name="isPlayer1">Indica si es el jugador 1 (true) o el boss (false)</param>
    private void SpawnPlayer(int id, Transform spawnPoint, bool isPlayer1)
    {
        // Validación del punto de spawn
        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint es null en BossInitializer");
            return;
        }

        // Buscar prefab correspondiente en la lista
        var entry = characterPrefabs.Find(c => c.id == id);

        if (entry == null || entry.prefab == null)
        {
            Debug.LogError($"BOSS SCENE: Prefab no encontrado para id {id}");
            return;
        }

        // Instanciar el prefab en la posición de spawn
        GameObject player = Instantiate(entry.prefab, spawnPoint.position, Quaternion.identity);

        // Asignar tag según sea jugador o boss
        player.tag = isPlayer1 ? "Player1" : "Player2";

        // Asignar layer del objeto raíz
        int layer = isPlayer1 ? LayerMask.NameToLayer("Player1") : LayerMask.NameToLayer("Player2");
        player.layer = layer;

        // Aplicar layer a todos los hijos
        foreach (Transform t in player.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;

        // Configurar el PlayerController
        var controller = player.GetComponent<PlayerController>();
        if (controller == null)
        {
            Debug.LogError("Player prefab no tiene PlayerController!");
            return;
        }

        // Asignar si es Player1 y la barra de vida correspondiente
        controller.isPlayer1 = isPlayer1;
        controller.healthBar = isPlayer1 ? p1Hud : bossHud;

        // Si es el boss, agregar componente AIController si no existe
        if (!isPlayer1)
        {
            if (player.GetComponent<AIController>() == null)
                player.AddComponent<AIController>();

            Debug.Log("Boss AI ACTIVATED");
        }

        // Ajustar las capas de ataque de los ScriptableObjects
        if (controller.characterData != null)
        {
            if (controller.characterData.basicAttack != null)
                controller.characterData.basicAttack.targetLayer = 1 << LayerMask.NameToLayer(isPlayer1 ? "Player2" : "Player1");

            if (controller.characterData.specialAttack != null)
                controller.characterData.basicAttack.targetLayer = 1 << LayerMask.NameToLayer(isPlayer1 ? "Player2" : "Player1");
        }
    }
}
