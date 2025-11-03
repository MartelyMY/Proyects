using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float damage = 10f;
    public LayerMask targetLayer;
    public float lifetime = 3f;
    public PlayerController owner;

    private void Start()
    {
        Destroy(gameObject, lifetime); // Se destruye solo después de unos segundos
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Evita golpear al jugador que lo disparó
        if (collision.gameObject == owner.gameObject)
            return;

        // Solo daña si está en la capa correcta
        if (((1 << collision.gameObject.layer) & targetLayer) != 0)
        {
            PlayerController enemy = collision.GetComponent<PlayerController>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject); // se destruye al impactar
            }
        }
    }
}
