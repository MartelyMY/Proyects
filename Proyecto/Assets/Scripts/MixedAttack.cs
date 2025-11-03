using UnityEngine;

[CreateAssetMenu(fileName = "MixedAttack", menuName = "Fighter/Attacks/Mixed")]
public class MixedAttack : BaseAttack
{
    [Header("Mixed Settings")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 8f;
    public float meleeRange = 1.5f;
    public LayerMask targetLayer;

    public override void PerformAttack(PlayerController player, Transform origin)
    {
        // Daño cuerpo a cuerpo
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, meleeRange, targetLayer);
        foreach (var hit in hits)
        {
            if (hit.gameObject == player.gameObject) continue;
            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy != null)
                enemy.TakeDamage(damage * 0.5f); // daño reducido
        }

        // Disparo del proyectil
        if (projectilePrefab != null)
        {
            GameObject projectile = Instantiate(projectilePrefab, origin.position, origin.rotation);
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                Vector2 dir = player.facingRight ? Vector2.right : Vector2.left;
                rb.velocity = dir * projectileSpeed;
            }

            Projectile proj = projectile.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.damage = damage * 0.75f;
                proj.targetLayer = targetLayer;
                proj.owner = player;
            }
        }
    }
}
