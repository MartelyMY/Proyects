using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Clase base abstracta para todos los ataques del juego.
/// Los ataques deben heredarse de esta clase y definir su comportamiento
/// implementando el método PerformAttack.
/// </summary>
public abstract class BaseAttack : ScriptableObject
{
    // Cantidad de daño que inflige el ataque.
    public float damage = 10f;

    // Alcance máximo del ataque.
    public float range = 1f;

    // Tiempo de reutilización entre usos del ataque.
    public float cooldown = 0.5f;

    // Indica si el ataque es a distancia.
    public bool isRanged = false;

    // Indica si el ataque pertenece al "Spirit Mode"
    // o alguna habilidad especial relacionada.
    public bool isSpirit = false;

    /// <summary>
    /// Ejecuta el ataque.
    /// Las clases derivadas deben implementar la lógica específica aquí.
    /// </summary>
    /// <param name="player">Referencia al jugador que realiza el ataque.</param>
    /// <param name="origin">Transform desde donde se origina el ataque (posible punto de impacto o spawn).</param>
    public abstract void PerformAttack(PlayerController player, Transform origin);
}
