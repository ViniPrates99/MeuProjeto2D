using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;          // quem a câmera segue
    [SerializeField] private float smoothTime = 0.15f;  // quanto menor, mais "grudada"
    [SerializeField] private Vector2 offset = new Vector2(0f, 1.5f);

    [Header("Limites da fase")]
    [SerializeField] private float minX = 0f;    // não mostra o vazio à esquerda
    [SerializeField] private float maxX = 100f;  // nem à direita do fim da fase
    [SerializeField] private float minY = 0f;    // nem embaixo do chão

    private Vector3 velocity; // usado internamente pelo SmoothDamp

    // LateUpdate: roda depois de todos os Update, ou seja, depois do player se mover
    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z);  // o Z da câmera nunca muda

        desired.x = Mathf.Clamp(desired.x, minX, maxX);
        desired.y = Mathf.Max(desired.y, minY);

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}