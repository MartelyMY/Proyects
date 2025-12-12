using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Networking;

/// <summary>
/// Controla el comportamiento de un jugador, incluyendo movimiento, ataques, salud, animaciones y colisiones.
/// Funciona tanto para jugadores humanos como para AI.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Datos del personaje")]
    public CharacterData characterData;
    private float speed;
    private float jumpForce;
    private float maxHealth;
    private float currentHealth;
    private float crouchHeight;

    [Header("Componentes")]
    [SerializeField] private Rigidbody2D rb;
    private Animator animator;
    private BoxCollider2D boxCollider;
    private Collider2D otherPlayerCollider;
    private AudioSource audioSource;
    [SerializeField] private AudioClip punchSound;

    private Vector2 moveInput;
    private string playerTag;
    private bool isCrouching = false;
    private bool isJumping = false;
    private bool isBlocking = false;
    private bool isPunching = false;
    public bool facingRight = true;

    [Header("Ataque")]
    public Transform attackOrigin;

    [Header("UI y Sonido")]
    public Image healthBar;
    [SerializeField] private Gradient healthGradient;

    private Vector2 originalSize;
    private Vector2 originalOffset;

    public bool isPlayer1;
    public int playerID;
    [HideInInspector] public bool lastHitWasSpecial = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        audioSource = GetComponent<AudioSource>();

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
                animator.runtimeAnimatorController = characterData.animatorController;
        }

        currentHealth = maxHealth;
    }

    void Start()
    {
        playerTag = gameObject.tag;
        playerID = (playerTag == "Player1") ? 1 : 2;
        Debug.Log(gameObject.name + " asignado playerID = " + playerID);

        GameObject otherPlayer = GameObject.FindGameObjectWithTag(playerTag == "Player1" ? "Player2" : "Player1");
        if (otherPlayer != null)
            otherPlayerCollider = otherPlayer.GetComponent<Collider2D>();

        // Crear AttackOrigin si no existe y forzar Z=0
        if (attackOrigin == null)
        {
            GameObject origin = new GameObject("AttackOrigin");
            origin.transform.parent = transform;
            origin.transform.localPosition = new Vector3(1.0f, 0.25f, 0f);
            attackOrigin = origin.transform;
        }
        else
        {
            // asegurar valores correctos
            attackOrigin.localPosition = new Vector3(Mathf.Abs(attackOrigin.localPosition.x), 0.25f, 0f);
            attackOrigin.localPosition = new Vector3(attackOrigin.localPosition.x * (facingRight ? 1f : -1f), 0.25f, 0f);
        }
    }

    void Update()
    {
        // Escape para volver al StartScene
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("StartScene");
        }

        // INPUT HORIZONTAL (teclas reasignables)
        float h = 0f;
        if (playerTag == "Player1")
        {
            if (Input.GetKey(InputManager.P1_Left)) h = -1;
            if (Input.GetKey(InputManager.P1_Right)) h = 1;
        }
        else
        {
            if (Input.GetKey(InputManager.P2_Left)) h = -1;
            if (Input.GetKey(InputManager.P2_Right)) h = 1;
        }
        // Actualizamos moveInput; FixedUpdate aplicará la velocidad física
        moveInput = new Vector2(h, 0);

        // ACCIONES (leer teclas y actualizar flags)
        if (playerTag == "Player1")
        {
            HandleActions(
                InputManager.P1_Up,
                InputManager.P1_Down,
                InputManager.P1_Block,
                InputManager.P1_Basic,
                InputManager.P1_Special
            );
        }
        else
        {
            HandleActions(
                InputManager.P2_Up,
                InputManager.P2_Down,
                InputManager.P2_Block,
                InputManager.P2_Basic,
                InputManager.P2_Special
            );
        }

        //PRIORIDAD DE ANIMACIONES
        animator.SetBool("IsJumping", isJumping);

        float rawSpeed = Mathf.Abs(moveInput.x);

        // Normalizamos valores muy pequeños que causan parpadeos
        if (rawSpeed < 0.1f)
            rawSpeed = 0f;

        // Animaciones
        bool isMoving = rawSpeed > 0f;

        // Si está en el aire, Speed = 0 siempre
        if (!isJumping)
            animator.SetFloat("Speed", rawSpeed);
        else
            animator.SetFloat("Speed", 0f);


        // Actualizamos estados que deben reflejar flags actuales
        animator.SetBool("IsCrouching", isCrouching);
        animator.SetBool("IsBlocking", isBlocking);
    }

    void FixedUpdate()
    {
        // Movimiento físico (centralizado en FixedUpdate)
        rb.velocity = new Vector2(moveInput.x * speed, rb.velocity.y);

        // Flip visual si hace falta
        if (moveInput.x != 0)
        {
            bool shouldFaceRight = moveInput.x > 0;
            if (shouldFaceRight != facingRight)
                Flip();
        }
    }

    /// <summary>
    /// Procesa acciones básicas del jugador: salto, agacharse, bloqueo y ataques.
    /// </summary>
    private void HandleActions(KeyCode jumpKey, KeyCode crouchKey, KeyCode blockKey, KeyCode basicKey, KeyCode specialKey)
    {
        if (Input.GetKeyDown(jumpKey) && !isJumping)
            Jump();

        if (Input.GetKey(crouchKey))
            Crouch();
        else
            ResetHeight();

        animator.SetBool("IsCrouching", isCrouching);

        isBlocking = Input.GetKey(blockKey);
        animator.SetBool("IsBlocking", isBlocking);

        // ATAQUE BÁSICO (SE PERMITE EN EL AIRE Y AGACHADO)
        if (Input.GetKeyDown(basicKey))
            PerformAttack(characterData.basicAttack);

        // ATAQUE ESPECIAL SOLO EN EL SUELO Y SIN AGACHAR
        if (Input.GetKeyDown(specialKey))
        {
            if (isCrouching || isJumping)
            {
                Debug.Log("SpecialAttack cancelado por condición inválida.");
                return;
            }

            PerformAttack(characterData.specialAttack);
        }
    }

    public void PerformAttack(BaseAttack attack)
    {
        if (attack == null)
        {
            Debug.LogWarning("PerformAttack: attack nulo en " + gameObject.name);
            return;
        }

        moveInput = Vector2.zero;
        rb.velocity = new Vector2(0, rb.velocity.y);
        animator.SetFloat("Speed", 0);

        bool isSpecial = (attack == characterData.specialAttack);
        isPunching = true;

        // Guardamos el tipo de ataque para usos posteriores (boss unlock, etc.)
        lastHitWasSpecial = isSpecial;

        // INTERRUPT: limpiar triggers previos para forzar transición inmediata
        animator.ResetTrigger("BasicAttack");
        animator.ResetTrigger("SpecialAttack");

        // Lanzamos animación apropiada (esto suele interrumpir si tu Animator tiene transiciones con "Has Exit Time" = false)
        if (isSpecial)
            animator.SetTrigger("SpecialAttack");
        else
            animator.SetTrigger("BasicAttack");

        // Ejecutar la lógica del ataque (cada tipo sabe lo suyo)
        // NOTA: la firma esperada es PerformAttack(player, origin)
        attack.PerformAttack(this, attackOrigin, isSpecial);

        if (audioSource && punchSound)
            audioSource.PlayOneShot(punchSound);

        // Reset del estado de punch (mantener breve)
        Invoke(nameof(ResetPunch), 0.3f);
    }

    // Helper para chequeo melee (para llamadas externas si las hay)
    public void PerformMeleeHitCheck(float range, LayerMask targetLayer, float damage, bool isSpecial)
    {
        // Asegurarse que attackOrigin existe
        if (attackOrigin == null)
        {
            Debug.LogWarning("AttackOrigin nulo");
            return;
        }

        // Esto es la forma correcta de llamar a OverlapCircleAll con LayerMask
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackOrigin.position, range, targetLayer);

        Debug.Log("Detectados " + hits.Length + " posibles objetivos.");

        foreach (var hit in hits)
        {
            PlayerController enemy = hit.GetComponent<PlayerController>();
            if (enemy == null) continue;
            if (enemy.isPlayer1 == this.isPlayer1) continue; // evita golpear mismo equipo

            Debug.Log("GOLPE DETECTADO A: " + enemy.name);
            enemy.TakeDamage(damage, isSpecial);

            ComboManager.Instance?.RegisterHit();
        }
    }


    public void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x = facingRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;

        if (attackOrigin != null)
            attackOrigin.localPosition = new Vector3(facingRight ? Mathf.Abs(attackOrigin.localPosition.x) : -Mathf.Abs(attackOrigin.localPosition.x),
                                                     0.25f, 0f);
    }

    private void Jump()
    {
        rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        isJumping = true;
        animator.SetBool("IsJumping", true);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Field"))
        {
            isJumping = false;
            animator.SetBool("IsJumping", false);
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

    public void TakeDamage(float damage, bool wasSpecial)
    {
        if (isBlocking) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        ComboManager.Instance?.RegisterHit();

        Debug.Log(gameObject.name + " recibió " + damage + " de daño.");

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            lastHitWasSpecial = wasSpecial;
            Die();
        }
    }

    private void UpdateHealthBar()
    {
        if (healthBar)
        {
            healthBar.fillAmount = currentHealth / maxHealth;
            healthBar.color = healthGradient.Evaluate(healthBar.fillAmount);
        }
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} ha sido derrotado.");

        bool isP1 = CompareTag("Player1");

        // CASO: Boss muerto
        if (MatchSettings.isSecretBoss && !isP1)
        {
            bool unlocked = lastHitWasSpecial;

            StartCoroutine(SaveBossUnlock(unlocked));

            BossSceneManager boss = FindObjectOfType<BossSceneManager>();
            if (boss != null)
                boss.OnBossKilled(unlocked);

            return;
        }

        // CASO: Modo arena
        if (MatchSettings.isArenaMode)
        {
            if (ArenaManager.Instance != null)
                ArenaManager.Instance.PlayerDied(isP1);

            return;
        }

        // Combate normal
        if (CombatManager.Instance != null)
        {
            CombatManager.Instance.OnPlayerDeath(isP1);
        }
    }

    private IEnumerator SaveBossUnlock(bool unlocked)
    {
        WWWForm form = new WWWForm();
        form.AddField("user_id", PlayerDataManager.Instance.currentUser != null ? PlayerDataManager.Instance.currentUser.id_usuario : 0);
        form.AddField("character_id", 11);
        form.AddField("unlocked", unlocked ? "S" : "N");

        using (UnityWebRequest www = UnityWebRequest.Post("http://localhost/Backend/unlockCharacter.php", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
                Debug.LogWarning("No se pudo guardar el desbloqueo del boss");
            else
                Debug.Log("Boss guardado con unlocked = " + (unlocked ? "S" : "N"));
        }
    }

    public void ResetPunch()
    {
        isPunching = false;
        animator.ResetTrigger("BasicAttack");
    }

    // Move usado por IA: actualiza moveInput para que FixedUpdate mueva el personaje
    public void Move(float direction)
    {
        moveInput = new Vector2(direction, 0);
        // Nota: NO tocar directamente rb.velocity aquí (lo hace FixedUpdate).
        // Actualizamos animación para reflejar la intención inmediata
        if (animator != null)
            animator.SetFloat("Speed", Mathf.Abs(direction));
    }

    public void PerformAI_Attack()
    {
        PerformAttack(characterData.basicAttack);
    }

    private void OnDrawGizmos()
    {
        if (attackOrigin == null) return;
        Gizmos.color = Color.red;
        float r = 1f;
        if (characterData != null && characterData.basicAttack != null)
        {
            r = characterData.basicAttack.range;
        }
        Gizmos.DrawWireSphere(attackOrigin.position, r);
    }
}
