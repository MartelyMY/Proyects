using UnityEngine;

[CreateAssetMenu(fileName = "MixedAttack", menuName = "Fighter/Attacks/Mixed")]
public class MixedAttack : BaseAttack
{
    [Header("Mixed Settings")]
    public GameObject projectilePrefab; // Prefab del proyectil que se disparará
    public float projectileSpeed = 8f;  // Velocidad del proyectil
    public float meleeRange = 1.5f;     // Alcance del ataque cuerpo a cuerpo
    public LayerMask targetLayer;       // Capa de los enemigos que se pueden dañar

    // Método que realiza el ataque
    public override void PerformAttack(PlayerController player, Transform origin)
    {
        // --- Ataque cuerpo a cuerpo ---
        // Detecta todos los enemigos dentro del rango melee
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, meleeRange, targetLayer);

        foreach (var hit in hits)
        {
            // Ignora al jugador que realiza el ataque
            if (hit.gameObject == player.gameObject) continue;

            // Intenta obtener el script PlayerController del enemigo
            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy != null)
                enemy.TakeDamage(damage * 0.5f); // Aplica daño reducido (50%)
        }

        // --- Ataque a distancia (proyectil) ---
        if (projectilePrefab != null)
        {
            // Instancia el proyectil en la posición y rotación del origen
            GameObject projectile = Instantiate(projectilePrefab, origin.position, origin.rotation);
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                // Define la dirección del proyectil según la orientación del jugador
                Vector2 dir = player.facingRight ? Vector2.right : Vector2.left;
                rb.velocity = dir * projectileSpeed;
            }

            // Configura el proyectil
            Projectile proj = projectile.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.damage = damage * 0.75f; // Aplica 75% del daño total
                proj.targetLayer = targetLayer; // Define las capas de enemigos afectadas
                proj.owner = player; // Guarda el dueño del proyectil
            }
        }
    }
}
