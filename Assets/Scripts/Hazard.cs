using UnityEngine;

public class Hazard : MonoBehaviour
{
    // OnTriggerStay: se o player continuar em cima depois de piscar, leva dano de novo
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerHealth health))
            health.TakeDamage(transform.position);
    }
}