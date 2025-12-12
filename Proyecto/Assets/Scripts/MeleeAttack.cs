using UnityEngine;

[CreateAssetMenu(fileName = "MeleeAttack", menuName = "Fighter/Attacks/Melee")]
public class MeleeAttack : BaseAttack
{
    // Máscara de capa opcional que se puede asignar desde el Inspector
    public LayerMask inspectorTargetLayer;

    /// <summary>
    /// Ejecuta el ataque cuerpo a cuerpo.
    /// Detecta enemigos dentro del rango y aplica daño.
    /// </summary>
    /// <param name="player">Referencia al PlayerController que realiza el ataque.</param>
    /// <param name="origin">Transform desde donde se origina el ataque.</param>
    /// <param name="isSpecial">Indica si es un ataque especial.</param>
    public override void PerformAttack(PlayerController player, Transform origin, bool isSpecial)
    {
        if (player == null || origin == null)
        {
            Debug.LogWarning("MeleeAttack: player u origin nulos");
            return;
        }

        // Selección automática de capa según el jugador
        LayerMask mask = LayerMask.GetMask(player.isPlayer1 ? "Player2" : "Player1");

        Debug.Log($"MeleeAttack ejecutado. Capa = {mask.value}, Rango = {range}");

        // Detectar todos los colliders dentro del rango
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, range, mask);
        Debug.Log("Detectados " + hits.Length + " objetivos.");

        foreach (var hit in hits)
        {
            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy == null) continue;

            // Evitar golpear aliados
            if (enemy.isPlayer1 == player.isPlayer1) continue;

            Debug.Log("Impacto en " + enemy.name);

            // Aplicar daño al enemigo
            enemy.TakeDamage(damage, isSpecial);

            // Registrar hit en el ComboManager
            ComboManager.Instance?.RegisterHit();
        }
    }
}
