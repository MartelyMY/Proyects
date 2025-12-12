using UnityEngine;

/// <summary>
/// Ataque de arma que puede dañar enemigos en un rango mayor que el melee básico
/// y aplicar empuje (knockback) opcional al enemigo.
/// </summary>
[CreateAssetMenu(fileName = "WeaponAttack", menuName = "Fighter/Attacks/Weapon")]
public class WeaponAttack : BaseAttack
{
    [Header("Weapon Attack Settings")]
    public LayerMask targetLayer;         // Capas de enemigos que pueden ser golpeados
    public float knockbackForce = 3f;     // Fuerza de empuje al enemigo (opcional)

    /// <summary>
    /// Ejecuta el ataque desde el origen definido
    /// </summary>
    public override void PerformAttack(PlayerController player, Transform origin, bool isSpecial)
    {
        // Detecta todos los enemigos en un círculo con el rango del arma
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, range, targetLayer);

        foreach (var hit in hits)
        {
            // Ignora al jugador que realiza el ataque
            if (hit.gameObject == player.gameObject) continue;

            // Si el collider pertenece a un enemigo, aplica daño
            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, isSpecial);

                // Aplica knockback si el enemigo tiene Rigidbody2D
                Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
                if (enemyRb != null)
                {
                    float direction = player.facingRight ? 1f : -1f;
                    enemyRb.AddForce(new Vector2(direction * knockbackForce, 0f), ForceMode2D.Impulse);
                }
            }
        }

        // Línea de depuración para visualizar el rango en escena
        Debug.DrawRay(origin.position, Vector2.right * (player.facingRight ? range : -range), Color.yellow, 0.3f);
    }
}
