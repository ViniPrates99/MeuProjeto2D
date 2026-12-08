using UnityEngine;
using UnityEngine.Serialization;

// Roda DEPOIS do CameraFollow, para não tremer
[DefaultExecutionOrder(100)]
public class Parallax : MonoBehaviour
{
    // 0 = move junto com o cenário (perto)   1 = fica grudado na câmera (muito longe)
    [FormerlySerializedAs("factor")]   // mantém o valor salvo quando o campo se chamava "factor"
    [Range(0f, 1f)] [SerializeField] private float factorX = 0.5f;
    [Range(0f, 1f)] [SerializeField] private float factorY = 1f;

    private Transform cam;
    private Vector3 startPos;
    private Vector3 camStart;

    void Start()
    {
        cam = Camera.main.transform;
        startPos = transform.position;
        camStart = cam.position;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - camStart;
        transform.position = new Vector3(
            startPos.x + delta.x * factorX,
            startPos.y + delta.y * factorY,
            startPos.z);
    }
}