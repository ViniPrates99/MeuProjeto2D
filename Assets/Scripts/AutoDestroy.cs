using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.35f;

    void Start()
    {
        Destroy(gameObject, lifetime); // some depois do tempo da animação
    }
}