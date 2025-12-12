using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla la IA de un personaje enemigo.
/// Se encarga de detectar al jugador, moverse hacia él y realizar ataques automáticos.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class AIController : MonoBehaviour
{
    private PlayerController controller; // Referencia al PlayerController del personaje
    private Transform playerTarget;       // Transform del jugador objetivo

    [Header("Configuración de IA")]
    public float moveRange = 5f;          // Distancia máxima para moverse hacia el jugador
    public float attackRange = 2f;        // Distancia mínima para iniciar un ataque
    public float decisionInterval = 1f;   // Tiempo entre decisiones de la IA

    private float nextDecisionTime;       // Tiempo en que la IA tomará su próxima decisión

    private void Start()
    {
        // Obtener referencia al PlayerController
        controller = GetComponent<PlayerController>();

        // Buscar al jugador objetivo
        FindPlayerTarget();
    }

    private void Update()
    {
        // Si no hay jugador, intentar encontrarlo
        if (playerTarget == null)
        {
            FindPlayerTarget();
            return;
        }

        // Tomar decisión de ataque según el intervalo de tiempo
        if (Time.time >= nextDecisionTime)
        {
            MakeDecision();
            nextDecisionTime = Time.time + decisionInterval;
        }

        // Manejar movimiento hacia el jugador
        HandleMovement();
    }

    /// <summary>
    /// Encuentra al jugador en la escena buscando por tag "Player1".
    /// </summary>
    void FindPlayerTarget()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player1");
        if (player != null)
            playerTarget = player.transform;
    }

    /// <summary>
    /// Maneja el movimiento del enemigo hacia el jugador.
    /// Incluye flip visual y detención cuando está en rango de ataque.
    /// </summary>
    void HandleMovement()
    {
        if (playerTarget == null) return;

        float distance = Vector2.Distance(transform.position, playerTarget.position);

        // Ajustar orientación hacia el jugador
        if ((playerTarget.position.x > transform.position.x && !controller.facingRight) ||
            (playerTarget.position.x < transform.position.x && controller.facingRight))
        {
            controller.Flip();
        }

        // Mover hacia el jugador si está fuera del rango de ataque
        if (distance > attackRange)
            controller.Move((playerTarget.position.x > transform.position.x) ? 1 : -1);
        else
            controller.Move(0); // Detenerse si está dentro del rango
    }

    /// <summary>
    /// Toma decisiones de ataque según la distancia al jugador.
    /// Si está dentro del rango, realiza un ataque automático.
    /// </summary>
    void MakeDecision()
    {
        float distance = Vector2.Distance(transform.position, playerTarget.position);

        // Atacar si el jugador está dentro del rango
        if (distance <= attackRange)
        {
            controller.PerformAI_Attack();
        }
    }
}
