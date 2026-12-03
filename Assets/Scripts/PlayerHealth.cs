using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float invincibleTime = 1.5f;      // tempo piscando, imune
    [SerializeField] private float hurtLockTime = 0.4f;        // tempo sem controle após o golpe
    [SerializeField] private Vector2 knockback = new Vector2(6f, 8f);
    [SerializeField] private float fallLimitY = -10f;          // abaixo disso = caiu no buraco
    [SerializeField] private AudioClip hurtSound;              // preencheremos na Etapa 7

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private PlayerMovement movement;

    private Vector3 respawnPoint;
    private bool invincible;

    private static readonly int HurtHash       = Animator.StringToHash("Hurt");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int IsClimbingHash = Animator.StringToHash("IsClimbing");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        respawnPoint = transform.position; // começa onde o player foi colocado na cena
    }

    void Update()
    {
        if (transform.position.y < fallLimitY)
            FellOff();
    }

    // Chamado por espinhos e inimigos
    public void TakeDamage(Vector2 damageSource)
    {
        if (invincible || GameManager.Instance.IsGameOver) return;

        GameManager.Instance.LoseLife();

        if (hurtSound != null)
            AudioManager.Instance.PlaySFX(hurtSound);

        // Empurra para o lado oposto de onde veio o dano
        float dir = transform.position.x < damageSource.x ? -1f : 1f;
        movement.StopClimbing();
        rb.linearVelocity = new Vector2(dir * knockback.x, knockback.y);

        StartCoroutine(HurtRoutine());
    }

    IEnumerator HurtRoutine()
    {
        invincible = true;

        // Tira o controle do jogador por um instante e toca a animação de dano
        movement.enabled = false;
        anim.SetBool(IsGroundedHash, true);   // impede o Animator de trocar para Jump/Fall durante o golpe
        anim.SetBool(IsClimbingHash, false);
        anim.SetTrigger(HurtHash);

        yield return new WaitForSeconds(hurtLockTime);
        movement.enabled = true;

        // Pisca enquanto está invencível
        float t = 0f;
        while (t < invincibleTime)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            t += 0.1f;
        }
        sr.enabled = true;
        invincible = false;
    }

    void FellOff()
    {
        GameManager.Instance.LoseLife();
        rb.linearVelocity = Vector2.zero;
        transform.position = respawnPoint;
    }
}