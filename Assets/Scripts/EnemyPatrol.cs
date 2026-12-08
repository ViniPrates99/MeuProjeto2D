using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrulha")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float patrolDistance = 3f;   // anda X tiles para cada lado

    [Header("Pisão")]
    [SerializeField] private float stompBounce = 10f;     // quique da raposa ao pisar
    [SerializeField] private int stompPoints = 50;

    [Header("Feedback")]
    [SerializeField] private GameObject deathEffect;
    [SerializeField] private AudioClip deathSound;        // som tocado ao ser derrotado

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float startX;
    private int dir = -1;     // começa indo para a esquerda
    private bool dead;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        startX = transform.position.x;
    }

    void FixedUpdate()
    {
        if (dead) return;

        // Chegou no limite? Inverte a direção
        if (transform.position.x < startX - patrolDistance) dir = 1;
        else if (transform.position.x > startX + patrolDistance) dir = -1;

        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);

        // O sprite do gambá olha para a esquerda; vira quando vai para a direita
        sr.flipX = dir > 0;
    }

        void OnCollisionEnter2D(Collision2D col)
    {
        if (dead) return;

        // Bateu de lado em algo que não é a raposa (pilastra, parede, outro inimigo): dá meia-volta
        if (!col.collider.CompareTag("Player"))
        {
            if (Mathf.Abs(col.GetContact(0).normal.x) > 0.5f)
                dir = -dir;
            return;
        }

        // O pé da raposa está acima do centro do inimigo? Então foi pisão
        bool fromAbove = col.collider.bounds.min.y > transform.position.y;

        if (fromAbove)
        {
            col.rigidbody.linearVelocity = new Vector2(col.rigidbody.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(stompPoints);
            Die();
        }
        else if (col.collider.TryGetComponent(out PlayerHealth health))
        {
            health.TakeDamage(transform.position);
        }
    }

    void Die()
    {
        dead = true;

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        if (deathSound != null)
            AudioManager.Instance.PlaySFX(deathSound);

        Destroy(gameObject);
    }

    // Desenha a área de patrulha na Scene (linha vermelha)
    void OnDrawGizmosSelected()
    {
        float center = Application.isPlaying ? startX : transform.position.x;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(center - patrolDistance, transform.position.y),
                        new Vector3(center + patrolDistance, transform.position.y));
    }
}