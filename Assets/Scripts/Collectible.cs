using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    [SerializeField] private int points = 10;
    [SerializeField] private GameObject pickupEffect;  // efeito visual
    [SerializeField] private AudioClip pickupSound;    // som tocado ao coletar

    private bool collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true; // evita contar duas vezes

        GameManager.Instance.AddCollectible(points);

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        if (pickupSound != null)
            AudioManager.Instance.PlaySFX(pickupSound);

        Destroy(gameObject);
    }
}