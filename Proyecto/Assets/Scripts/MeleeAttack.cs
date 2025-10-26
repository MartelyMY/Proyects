using UnityEngine;

[CreateAssetMenu(fileName = "MeleeAttack", menuName = "Fighter/Attacks/Melee")]
public class MeleeAttack : BaseAttack
{
    [Header("Melee Settings")]
    public LayerMask targetLayer;

    public override void PerformAttack(PlayerController player, Transform origin)
    {
        // Detecta a todos los enemigos en el rango
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, range, targetLayer);

        foreach (var hit in hits)
        {
            if (hit.gameObject != player.gameObject)
            {
                PlayerController enemy = hit.GetComponent<PlayerController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }
    }
}
