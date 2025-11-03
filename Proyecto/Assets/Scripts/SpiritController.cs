using UnityEngine;
using System.Collections;

public class SpiritController : MonoBehaviour
{
    private PlayerController owner;
    private SpiritAttack spiritData;
    private LayerMask targetLayer;
    private float summonTimer;
    private Transform targetEnemy;

    public float followDistance = 1.5f;
    public float moveSpeed = 5f;

    public void Initialize(PlayerController player, SpiritAttack data, LayerMask layer)
    {
        owner = player;
        spiritData = data;
        targetLayer = layer;
        summonTimer = data.summonDuration;

        StartCoroutine(SpiritLifetime());
        StartCoroutine(AutoAttackRoutine());
    }

    private void Update()
    {
        // Seguir al jugador
        if (owner != null)
        {
            Vector3 targetPos = owner.transform.position + (owner.facingRight ? Vector3.right : Vector3.left) * followDistance;
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);
        }
    }

    private IEnumerator AutoAttackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spiritData.attackInterval);
            AttackNearestEnemy();
        }
    }

    private void AttackNearestEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, spiritData.range, targetLayer);

        foreach (var hit in hits)
        {
            if (hit.gameObject == owner.gameObject) continue;

            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy != null)
            {
                enemy.TakeDamage(spiritData.damage);
                break; // ataca solo a uno por ciclo
            }
        }
    }

    private IEnumerator SpiritLifetime()
    {
        yield return new WaitForSeconds(summonTimer);
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spiritData != null ? spiritData.range : 2f);
    }
}
