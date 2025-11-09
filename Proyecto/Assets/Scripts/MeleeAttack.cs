using UnityEngine;

// Permite crear instancias de ataques cuerpo a cuerpo desde el menú de Assets
[CreateAssetMenu(fileName = "MeleeAttack", menuName = "Fighter/Attacks/Melee")]
public class MeleeAttack : BaseAttack
{
    [Header("Melee Settings")]
    public LayerMask targetLayer; // Define qué capas pueden ser golpeadas por este ataque

    // Implementación del ataque específico
    public override void PerformAttack(PlayerController player, Transform origin)
    {
        // Detecta todos los colliders dentro del rango alrededor del punto de origen que estén en la capa targetLayer
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, range, targetLayer);

        // Recorre todos los objetos detectados
        foreach (var hit in hits)
        {
            // Ignora al jugador que ejecuta el ataque
            if (hit.gameObject != player.gameObject)
            {
                // Intenta obtener el componente PlayerController del enemigo
                PlayerController enemy = hit.GetComponent<PlayerController>();
                if (enemy != null)
                {
                    // Aplica daño al enemigo
                    enemy.TakeDamage(damage);
                }
            }
        }
    }
}
