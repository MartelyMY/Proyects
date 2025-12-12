using UnityEngine;
using System.Collections;

/// <summary>
/// Ataque de tipo espíritu que invoca un espíritu que ataca automáticamente.
/// </summary>
[CreateAssetMenu(fileName = "SpiritAttack", menuName = "Fighter/Attacks/Spirit")]
public class SpiritAttack : BaseAttack
{
    [Header("Spirit Settings")]
    public GameObject spiritPrefab;       // Prefab del espíritu a instanciar
    public float summonDuration = 10f;    // Duración que el espíritu permanecerá en escena
    public float attackInterval = 1.5f;   // Intervalo entre ataques del espíritu
    public LayerMask targetLayer;         // Capas que el espíritu puede atacar

    /// <summary>
    /// Ejecuta el ataque de espíritu.
    /// </summary>
    /// <param name="player">Jugador que realiza el ataque.</param>
    /// <param name="origin">Transform desde donde se realiza el ataque.</param>
    public override void PerformAttack(PlayerController player, Transform origin, bool isSpecial)
    {
        if (spiritPrefab == null)
        {
            Debug.LogWarning("No se ha asignado un prefab de espíritu.");
            return; // Evita continuar si no hay prefab
        }

        // Determina la posición al lado del jugador (derecha o izquierda según orientación)
        Vector3 spawnPosition = origin.position + Vector3.right * (player.facingRight ? 1f : -1f);

        // Instancia el espíritu en la escena
        GameObject spirit = Instantiate(spiritPrefab, spawnPosition, Quaternion.identity);

        // Obtiene el controlador del espíritu para inicializarlo
        SpiritController controller = spirit.GetComponent<SpiritController>();

        if (controller != null)
        {
            // Inicializa el espíritu con el jugador, ataque y capa objetivo
            controller.Initialize(player, this, targetLayer);
        }
        else
        {
            // Muestra advertencia si el prefab no tiene un SpiritController
            Debug.LogWarning("El prefab del espíritu no tiene un SpiritController.");
        }
    }
}
