using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Escalada")]
    [SerializeField] private float climbSpeed = 4f;

    [Header("Áudio")]
    [SerializeField] private AudioClip jumpSound;

    [Header("Detecção de chão")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    // Componentes
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    // Estado
    private float moveInput;      // -1 esquerda, 1 direita
    private float verticalInput;  // -1 baixo, 1 cima
    private bool isRunning;
    private bool jumpPressed;
    private bool isGrounded;
    private bool onLadder;        // está dentro da área da escada?
    private bool isClimbing;      // está de fato escalando?
    private float defaultGravity;

    // Parâmetros do Animator
    private static readonly int SpeedHash      = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int VelocityYHash  = Animator.StringToHash("VelocityY");
    private static readonly int IsClimbingHash = Animator.StringToHash("IsClimbing");

    void Awake()
    {
        rb   = GetComponent<Rigidbody2D>();
        sr   = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        defaultGravity = rb.gravityScale;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // --- Input horizontal ---
        moveInput = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  moveInput -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1f;

        // --- Input vertical (escada) ---
        verticalInput = 0f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)   verticalInput += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) verticalInput -= 1f;

        isRunning = kb.leftShiftKey.isPressed;
        if (kb.spaceKey.wasPressedThisFrame) jumpPressed = true;

        // Começa a escalar ao apertar cima/baixo dentro da escada
        if (onLadder && verticalInput != 0) isClimbing = true;

        // Descendo e encostou no chão: solta da escada
        if (isClimbing && isGrounded && verticalInput < 0) isClimbing = false;

        if (moveInput != 0) sr.flipX = moveInput < 0;

        // --- Animação ---
        anim.SetFloat(SpeedHash, Mathf.Abs(moveInput));
        anim.SetBool(IsGroundedHash, isGrounded);
        anim.SetFloat(VelocityYHash, rb.linearVelocity.y);
        anim.SetBool(IsClimbingHash, isClimbing);

        // Parado na escada: congela a animação de escalar
        bool paradoNaEscada = isClimbing && verticalInput == 0 && moveInput == 0;
        anim.speed = paradoNaEscada ? 0f : 1f;
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isClimbing)
        {
            // Na escada: sem gravidade, movimento livre para cima e para baixo
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(moveInput * walkSpeed * 0.5f, verticalInput * climbSpeed);

            // Pular para fora da escada
            if (jumpPressed)
            {
                isClimbing = false;
                rb.gravityScale = defaultGravity;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                AudioManager.Instance.PlaySFX(jumpSound);
            }
        }
        else
        {
            // Movimento normal
            rb.gravityScale = defaultGravity;

            float speed = isRunning ? runSpeed : walkSpeed;
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

            if (jumpPressed && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                AudioManager.Instance.PlaySFX(jumpSound);
            }
        }

        jumpPressed = false;
    }

    // Chamado pelo PlayerHealth ao levar dano: solta da escada
    public void StopClimbing()
    {
        isClimbing = false;
        rb.gravityScale = defaultGravity;
    }

    // --- Detecção da escada (Triggers) ---
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder")) onLadder = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            onLadder = false;
            isClimbing = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}