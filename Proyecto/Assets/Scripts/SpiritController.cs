using UnityEngine;
using System.Collections;

/// <summary>
/// Controla el comportamiento de un espíritu invocado por un ataque tipo SpiritAttack.
/// Se encarga de seguir al jugador, atacar automáticamente y autodestruirse al terminar su duración.
/// </summary>
public class SpiritController : MonoBehaviour
{
    // Datos del jugador que invocó el espíritu
    private PlayerController owner;
    // Datos del ataque de tipo espíritu
    private SpiritAttack spiritData;
    // Capa de los enemigos que el espíritu puede atacar
    private LayerMask targetLayer;
    // Temporizador de duración del espíritu
    private float summonTimer;
    // Transform del enemigo objetivo actual (opcional)
    private Transform targetEnemy;

    [Header("Movimiento")]
    public float followDistance = 1.5f; // Distancia a la que se mantiene detrás o delante del jugador
    public float moveSpeed = 5f;        // Velocidad de seguimiento

    /// <summary>
    /// Inicializa el espíritu con datos del jugador, ataque y capa objetivo.
    /// </summary>
    public void Initialize(PlayerController player, SpiritAttack data, LayerMask layer)
    {
        owner = player;
        spiritData = data;
        targetLayer = layer;
        summonTimer = data.summonDuration;

        // Comienza la vida útil del espíritu y su ataque automático
        StartCoroutine(SpiritLifetime());
        StartCoroutine(AutoAttackRoutine());
    }

    private void Update()
    {
        // Seguir al jugador mientras exista
        if (owner != null)
        {
            Vector3 targetPos = owner.transform.position + (owner.facingRight ? Vector3.right : Vector3.left) * followDistance;
            // Suaviza el movimiento con Lerp
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);
        }
    }

    /// <summary>
    /// Rutina que realiza ataques automáticos periódicamente
    /// </summary>
    private IEnumerator AutoAttackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spiritData.attackInterval);
            AttackNearestEnemy();
        }
    }

    /// <summary>
    /// Busca enemigos en rango y ataca al primero encontrado
    /// </summary>
    private void AttackNearestEnemy()
    {
        // Detecta todos los enemigos en el rango definido
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, spiritData.range, targetLayer);

        foreach (var hit in hits)
        {
            // Ignora al jugador dueño del espíritu
            if (hit.gameObject == owner.gameObject) continue;

            // Aplica daño al primer enemigo encontrado
            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy != null)
            {
                enemy.TakeDamage(spiritData.damage, spiritData.isSpecial);
                break; // ataca solo a uno por ciclo
            }
        }
    }

    /// <summary>
    /// Controla la duración de vida del espíritu y lo destruye al expirar
    /// </summary>
    private IEnumerator SpiritLifetime()
    {
        yield return new WaitForSeconds(summonTimer);
        Destroy(gameObject);
    }

    /// <summary>
    /// Dibuja un gizmo en el editor para visualizar el rango de ataque
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spiritData != null ? spiritData.range : 2f);
    }
}
