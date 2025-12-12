using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Propiedades del proyectil")]
    public float damage = 10f; // Daño que inflige el proyectil
    public LayerMask targetLayer; // Capa de los objetos que puede dañar
    public float lifetime = 3f; // Tiempo de vida antes de autodestruirse
    public PlayerController owner; // Referencia al jugador que disparó el proyectil
    public bool wasSpecial;


    private void Start()
    {
        // Destruye el proyectil automáticamente después de 'lifetime' segundos
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignorar colisiones con el propietario
        if (collision.gameObject == owner?.gameObject) return;

        PlayerController pc = collision.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.TakeDamage(damage, wasSpecial);
        }
        else
        {
            // Puede chocar con suelo u otro objeto - destruir el proyectil si procede
            // Debug.Log("Proyectil colisionó con " + collision.name + " que no es PlayerController");
        }

        // destruir proyectil después de impactar
        Destroy(gameObject);
    }


}
