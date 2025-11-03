using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "SpiritAttack", menuName = "Fighter/Attacks/Spirit")]
public class SpiritAttack : BaseAttack
{
    [Header("Spirit Settings")]
    public GameObject spiritPrefab;
    public float summonDuration = 10f;
    public float attackInterval = 1.5f;
    public LayerMask targetLayer;

    public override void PerformAttack(PlayerController player, Transform origin)
    {
        if (spiritPrefab == null)
        {
            Debug.LogWarning("No se ha asignado un prefab de espíritu.");
            return;
        }

        // Instanciar el espíritu al lado del jugador
        GameObject spirit = Instantiate(spiritPrefab, origin.position + Vector3.right * (player.facingRight ? 1f : -1f), Quaternion.identity);
        SpiritController controller = spirit.GetComponent<SpiritController>();

        if (controller != null)
        {
            controller.Initialize(player, this, targetLayer);
        }
        else
        {
            Debug.LogWarning("El prefab del espíritu no tiene un SpiritController.");
        }
    }
}
