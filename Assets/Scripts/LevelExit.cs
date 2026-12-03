using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextScene = "Fase2";  // nome exato da próxima cena
    [SerializeField] private float delay = 1f;
    [SerializeField] private AudioClip winSound;

    private bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;

        AudioManager.Instance.PlaySFX(winSound);

        // Congela a raposa enquanto a fase termina
        other.GetComponent<PlayerMovement>().enabled = false;
        other.attachedRigidbody.linearVelocity = Vector2.zero;

        StartCoroutine(LoadNext());
    }

    IEnumerator LoadNext()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(nextScene);
    }
}