using UnityEngine;

[CreateAssetMenu(fileName = "RangedAttack", menuName = "Fighter/Attacks/Ranged")]
public class RangedAttack : BaseAttack
{
    [Header("Ranged Settings")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 10f;
    public LayerMask targetLayer;

    public override void PerformAttack(PlayerController player, Transform origin)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("No hay prefab asignado para el proyectil.");
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, origin.position, origin.rotation);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 direction = player.facingRight ? Vector2.right : Vector2.left;
            rb.velocity = direction * projectileSpeed;
        }

        Projectile projScript = projectile.GetComponent<Projectile>();
        if (projScript != null)
        {
            projScript.damage = damage;
            projScript.targetLayer = targetLayer;
            projScript.owner = player;
        }
    }
}
