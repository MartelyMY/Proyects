using UnityEngine;

[CreateAssetMenu(fileName = "RangedAttack", menuName = "Fighter/Attacks/Ranged")]
public class RangedAttack : BaseAttack
{
    [Header("Configuración del ataque a distancia")]
    public GameObject projectilePrefab; // Prefab del proyectil que se instanciará
    public float projectileSpeed = 10f; // Velocidad a la que se moverá el proyectil
    public LayerMask targetLayer; // Capas que el proyectil puede dañar

    // Implementación del ataque
    public override void PerformAttack(PlayerController player, Transform origin)
    {
        // Verifica que exista un prefab asignado
        if (projectilePrefab == null)
        {
            Debug.LogWarning("No hay prefab asignado para el proyectil.");
            return;
        }

        // Instancia el proyectil en la posición y rotación del origen
        GameObject projectile = Instantiate(projectilePrefab, origin.position, origin.rotation);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

        // Si el proyectil tiene Rigidbody2D, asigna la velocidad en la dirección correcta
        if (rb != null)
        {
            Vector2 direction = player.facingRight ? Vector2.right : Vector2.left;
            rb.velocity = direction * projectileSpeed;
        }

        // Configura el script Projectile del proyectil instanciado
        Projectile projScript = projectile.GetComponent<Projectile>();
        if (projScript != null)
        {
            projScript.damage = damage;          // Daño que infligirá
            projScript.targetLayer = targetLayer; // Capas que puede dañar
            projScript.owner = player;           // Asigna el dueño para evitar que se dañe a sí mismo
        }
    }
}
