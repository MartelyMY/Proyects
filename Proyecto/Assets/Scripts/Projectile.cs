using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Propiedades del proyectil")]
    public float damage = 10f; // Daño que inflige el proyectil
    public LayerMask targetLayer; // Capa de los objetos que puede dañar
    public float lifetime = 3f; // Tiempo de vida antes de autodestruirse
    public PlayerController owner; // Referencia al jugador que disparó el proyectil

    private void Start()
    {
        // Destruye el proyectil automáticamente después de 'lifetime' segundos
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Evita que el proyectil dañe al jugador que lo disparó
        if (collision.gameObject == owner.gameObject)
            return;

        // Verifica si el objeto colisionado está en la capa correcta
        if (((1 << collision.gameObject.layer) & targetLayer) != 0)
        {
            // Intenta obtener el componente PlayerController del objetivo
            PlayerController enemy = collision.GetComponent<PlayerController>();
            if (enemy != null)
            {
                // Aplica daño al enemigo
                enemy.TakeDamage(damage);

                // Destruye el proyectil al impactar
                Destroy(gameObject);
            }
        }
    }
}
