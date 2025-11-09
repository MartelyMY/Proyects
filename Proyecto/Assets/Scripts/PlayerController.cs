using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Datos del personaje")]
    [SerializeField] private CharacterData characterData; // ScriptableObject con los datos del personaje
    private float speed;           // Velocidad de movimiento
    private float jumpForce;       // Fuerza de salto
    private float maxHealth;       // Vida máxima
    private float currentHealth;   // Vida actual
    private float crouchHeight;    // Altura al agacharse

    [Header("Componentes")]
    [SerializeField] private Rigidbody2D rb; // Rigidbody para física
    private Animator animator;               // Animator del personaje
    private BoxCollider2D boxCollider;       // Collider para detectar colisiones
    private Collider2D otherPlayerCollider;  // Collider del otro jugador
    private AudioSource audioSource;         // Fuente de audio
    private AudioClip punchSound;            // Sonido de golpe

    private Vector2 moveInput;               // Entrada horizontal del jugador
    private string playerTag;                // Tag del jugador (Player1/Player2)
    private bool isCrouching = false;       
    private bool isJumping = false;
    private bool isBlocking = false;
    private bool isPunching = false;
    public bool facingRight = true;          // Dirección que mira el personaje

    [Header("Ataque")]
    public Transform attackOrigin;           // Punto desde donde se realiza el ataque

    [Header("UI y Sonido")]
    [SerializeField] private Image healthBar;    // Barra de vida
    [SerializeField] private Gradient healthGradient; // Color de la barra según vida

    private Vector2 originalSize; // Tamaño original del collider
    private Vector2 originalOffset; // Offset original del collider

    void Start()
    {
        // Obtener componentes necesarios
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        audioSource = GetComponent<AudioSource>();
        playerTag = gameObject.tag;

        // Guardar tamaño y offset original del collider
        if (boxCollider != null)
        {
            originalSize = boxCollider.size;
            originalOffset = boxCollider.offset;
        }

        // Configurar datos del personaje desde CharacterData
        if (characterData != null)
        {
            speed = characterData.speed;
            jumpForce = characterData.jumpForce;
            maxHealth = characterData.maxHealth;
            crouchHeight = characterData.crouchHeight;

            if (characterData.animatorController != null)
                animator.runtimeAnimatorController = characterData.animatorController;
        }

        currentHealth = maxHealth; // Iniciar con vida completa

        // Encontrar al otro jugador para ignorar colisiones si es necesario
        GameObject otherPlayer = GameObject.FindGameObjectWithTag(playerTag == "Player1" ? "Player2" : "Player1");
        if (otherPlayer != null)
            otherPlayerCollider = otherPlayer.GetComponent<Collider2D>();

        // Crear un punto de ataque si no está asignado
        if (attackOrigin == null)
        {
            GameObject origin = new GameObject("AttackOrigin");
            origin.transform.parent = transform;
            origin.transform.localPosition = new Vector3(1f, 0f, 0f);
            attackOrigin = origin.transform;
        }
    }

    void Update()
    {
        // Obtener movimiento y acciones según el jugador
        if (playerTag == "Player1")
        {
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal_P1"), 0);
            HandleActions(KeyCode.W, KeyCode.S, KeyCode.K, KeyCode.J, KeyCode.L);
        }
        else if (playerTag == "Player2")
        {
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal_P2"), 0);
            HandleActions(KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.X, KeyCode.Z, KeyCode.C);
        }

        // Girar sprite según dirección de movimiento
        if (moveInput.x != 0)
        {
            bool shouldFaceRight = moveInput.x > 0;
            if (shouldFaceRight != facingRight)
                Flip();
        }

        animator.SetFloat("Speed", Mathf.Abs(moveInput.x));
    }

    void FixedUpdate()
    {
        // Aplicar movimiento horizontal
        rb.velocity = new Vector2(moveInput.x * speed, rb.velocity.y);
    }

    private void HandleActions(KeyCode jumpKey, KeyCode crouchKey, KeyCode blockKey, KeyCode basicKey, KeyCode specialKey)
    {
        // Saltar si presiona tecla de salto y no está saltando
        if (Input.GetKeyDown(jumpKey) && !isJumping)
            Jump();

        // Agacharse si se mantiene la tecla de agacharse
        if (Input.GetKey(crouchKey))
            Crouch();
        else
            ResetHeight();

        animator.SetBool("IsCrouching", isCrouching);

        // Bloqueo
        isBlocking = Input.GetKey(blockKey);
        animator.SetBool("IsBlocking", isBlocking);

        // Ataque básico
        if (Input.GetKeyDown(basicKey))
            PerformAttack(characterData.basicAttack);

        // Ataque especial
        if (Input.GetKeyDown(specialKey))
            PerformAttack(characterData.specialAttack);
    }

    private void PerformAttack(BaseAttack attack)
    {
        if (attack == null) return;

        isPunching = true;
        animator.SetTrigger("Punch");

        // Configurar proyectil si es un ataque a distancia
        if (attack is RangedAttack rangedAttack && rangedAttack.projectilePrefab != null)
        {
            var proj = rangedAttack.projectilePrefab.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.targetLayer = LayerMask.GetMask(playerTag == "Player1" ? "Player2" : "Player1");
            }
        }

        // Ejecutar ataque
        attack.PerformAttack(this, attackOrigin);

        // Reproducir sonido del golpe
        if (audioSource && punchSound)
            audioSource.PlayOneShot(punchSound);

        // Reiniciar animación de golpe después de 0.3s
        Invoke(nameof(ResetPunch), 0.3f);
    }

    private void Flip()
    {
        // Cambiar dirección de mirada
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        // Ajustar posición del punto de ataque
        if (attackOrigin != null)
            attackOrigin.localPosition = new Vector3(facingRight ? 1f : -1f, 0f, 0f);
    }

    private void Jump()
    {
        rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        isJumping = true;
        animator.SetBool("IsJumping", true);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Detectar suelo
        if (collision.gameObject.CompareTag("Field"))
        {
            isJumping = false;
            animator.SetBool("IsJumping", false);

            // Restaurar colisiones con el otro jugador
            if (otherPlayerCollider != null)
                Physics2D.IgnoreCollision(boxCollider, otherPlayerCollider, false);
        }
    }

    private void Crouch()
    {
        if (boxCollider == null) return;
        isCrouching = true;
        boxCollider.size = new Vector2(originalSize.x, crouchHeight);
        float offsetY = (crouchHeight - originalSize.y) / 2;
        boxCollider.offset = new Vector2(originalOffset.x, originalOffset.y + offsetY);
    }

    private void ResetHeight()
    {
        if (boxCollider == null) return;
        isCrouching = false;
        boxCollider.size = originalSize;
        boxCollider.offset = originalOffset;
    }

    public void TakeDamage(float damage)
    {
        if (isBlocking) return; // No recibe daño si bloquea

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
            Die();
    }

    private void UpdateHealthBar()
    {
        if (healthBar)
        {
            // Actualiza el relleno de la barra y el color según la vida restante
            healthBar.fillAmount = currentHealth / maxHealth;
            healthBar.color = healthGradient.Evaluate(healthBar.fillAmount);
        }
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} ha sido derrotado.");
        SceneManager.LoadScene("FinalScene"); // Carga escena de derrota
    }

    public void ResetPunch()
    {
        // Reinicia animación de golpe
        isPunching = false;
        animator.ResetTrigger("Punch");
    }
}
