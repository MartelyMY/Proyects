using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Datos del personaje")]
    [SerializeField] private CharacterData characterData;
    private float speed;
    private float jumpForce;
    private float maxHealth;
    private float currentHealth;
    private float crouchHeight;

    [SerializeField] private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveInput;
    private string playerTag;
    private bool isCrouching = false;
    private bool isJumping = false;
    private bool isBlocking = false;
    private bool isPunching = false;

    [Header("Ataque")]
    public Transform attackOrigin; // Punto desde donde se lanza el ataque
    public bool facingRight = true; // Controla la dirección del personaje

    [Header("Collider")]
    private BoxCollider2D boxCollider;
    private Vector2 originalSize;
    private Vector2 originalOffset;
    private Collider2D otherPlayerCollider;

    [Header("UI y Sonido")]
    [SerializeField] private Image healthBar;
    [SerializeField] private Gradient healthGradient;
    [SerializeField] private AudioSource audioSource;
    private AudioClip punchSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerTag = gameObject.tag;

        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            originalSize = boxCollider.size;
            originalOffset = boxCollider.offset;
        }

        if (characterData != null)
        {
            speed = characterData.speed;
            jumpForce = characterData.jumpForce;
            maxHealth = characterData.maxHealth;
            crouchHeight = characterData.crouchHeight;

            if (characterData.animatorController != null)
            {
                animator.runtimeAnimatorController = characterData.animatorController;
            }
        }

        currentHealth = maxHealth;

        GameObject otherPlayer = GameObject.FindGameObjectWithTag(playerTag == "Player1" ? "Player2" : "Player1");
        if (otherPlayer != null)
        {
            otherPlayerCollider = otherPlayer.GetComponent<Collider2D>();
        }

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
        // movimiento horizontal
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

        // Direccion del personaje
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
        rb.velocity = new Vector2(moveInput.x * speed, rb.velocity.y);
    }

    private void HandleActions(KeyCode jumpKey, KeyCode crouchKey, KeyCode blockKey, KeyCode basicKey, KeyCode specialKey)
    {
        // Saltar
        if (Input.GetKeyDown(jumpKey) && !isJumping)
            Jump();

        // Agacharse
        if (Input.GetKey(crouchKey))
            Crouch();
        else
            ResetHeight();

        animator.SetBool("IsCrouching", isCrouching);

        // Bloquear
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
        attack.PerformAttack(this, attackOrigin);
        if (audioSource && punchSound)
            audioSource.PlayOneShot(punchSound);
        Invoke(nameof(ResetPunch), 0.3f);
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        // Mover el punto de ataque al lado correcto
        if (attackOrigin != null)
            attackOrigin.localPosition = new Vector3(facingRight ? 1f : -1f, 0f, 0f);
    }

    void Jump()
    {
        rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        isJumping = true;
        animator.SetBool("IsJumping", true);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Field"))
        {
            isJumping = false;
            animator.SetBool("IsJumping", false);

            if (otherPlayerCollider != null)
                Physics2D.IgnoreCollision(boxCollider, otherPlayerCollider, false);
        }
    }

    void Crouch()
    {
        if (boxCollider == null) return;

        isCrouching = true;
        boxCollider.size = new Vector2(originalSize.x, crouchHeight);
        float offsetY = (crouchHeight - originalSize.y) / 2;
        boxCollider.offset = new Vector2(originalOffset.x, originalOffset.y + offsetY);
    }

    void ResetHeight()
    {
        if (boxCollider == null) return;

        isCrouching = false;
        boxCollider.size = originalSize;
        boxCollider.offset = originalOffset;
    }

    public void TakeDamage(float damage)
    {
        if (isBlocking)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
            Die();
    }

    void UpdateHealthBar()
    {
        if (healthBar)
        {
            healthBar.fillAmount = currentHealth / maxHealth;
            healthBar.color = healthGradient.Evaluate(healthBar.fillAmount);
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " ha sido derrotado.");
        SceneManager.LoadScene("FinalScene");
    }

    public void ResetPunch()
    {
        isPunching = false;
        animator.ResetTrigger("Punch");
    }
}
