using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Clase base abstracta para todos los ataques del juego.
/// Los ataques deben heredar de esta clase y definir su comportamiento
/// implementando el método PerformAttack.
/// </summary>
public abstract class BaseAttack : ScriptableObject
{
    /// <summary>
    /// Cantidad de daño que inflige el ataque.
    /// </summary>
    public float damage = 10f;

    /// <summary>
    /// Alcance máximo del ataque.
    /// </summary>
    public float range = 1f;

    /// <summary>
    /// Tiempo de reutilización entre usos del ataque.
    /// </summary>
    public float cooldown = 0.5f;

    /// <summary>
    /// Indica si el ataque es a distancia.
    /// </summary>
    public bool isRanged = false;

    /// <summary>
    /// Indica si el ataque pertenece al "Spirit Mode" o alguna habilidad especial relacionada.
    /// </summary>
    public bool isSpirit = false;

    /// <summary>
    /// Indica si el ataque es especial (por ejemplo, ataque cargado o ultimate).
    /// </summary>
    public bool isSpecial = false;

    /// <summary>
    /// Layer del objetivo del ataque. Utilizado para comprobar colisiones.
    /// </summary>
    [HideInInspector] public int targetLayer;

    /// <summary>
    /// Ejecuta el ataque.
    /// Las clases derivadas deben implementar la lógica específica de cada ataque.
    /// </summary>
    /// <param name="player">Referencia al jugador que realiza el ataque.</param>
    /// <param name="origin">Transform desde donde se origina el ataque (posible punto de impacto o spawn).</param>
    /// <param name="isSpecial">Indica si se trata de un ataque especial.</param>
    public abstract void PerformAttack(PlayerController player, Transform origin, bool isSpecial);
}
