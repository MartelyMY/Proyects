using UnityEngine;

[CreateAssetMenu(fileName = "WeaponAttack", menuName = "Fighter/Attacks/Weapon")]
public class WeaponAttack : BaseAttack
{
    [Header("Weapon Attack Settings")]
    public LayerMask targetLayer;
    public float knockbackForce = 3f; // Opcional: empuja un poco al enemigo

    public override void PerformAttack(PlayerController player, Transform origin)
    {
        // Detecta enemigos dentro del rango del arma (más grande que melee normal)
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, range, targetLayer);

        foreach (var hit in hits)
        {
            if (hit.gameObject == player.gameObject) continue;

            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy != null)
            {
                // Aplica daño
                enemy.TakeDamage(damage);

                // Aplica empuje (knockback) si tiene Rigidbody2D
                Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
                if (enemyRb != null)
                {
                    float direction = player.facingRight ? 1f : -1f;
                    enemyRb.AddForce(new Vector2(direction * knockbackForce, 0f), ForceMode2D.Impulse);
                }
            }
        }

        // Debug para visualizar el rango en escena
        Debug.DrawRay(origin.position, Vector2.right * (player.facingRight ? range : -range), Color.yellow, 0.3f);
    }
}
