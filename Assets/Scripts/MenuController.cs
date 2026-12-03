using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScoreText; // opcional: só na tela de vitória

    void Start()
    {
        if (finalScoreText != null && GameManager.Instance != null)
            finalScoreText.text = $"Pontuação final: {GameManager.Instance.Score}\nCerejas: {GameManager.Instance.Gems}";
    }

    public void StartGame()
    {
        if (GameManager.Instance != null) GameManager.Instance.ResetStats();
        SceneManager.LoadScene("Fase1");
    }

    public void Retry()
    {
        string level = "Fase1";
        if (GameManager.Instance != null)
        {
            if (!string.IsNullOrEmpty(GameManager.Instance.LastLevel))
                level = GameManager.Instance.LastLevel;
            GameManager.Instance.ResetStats();
        }
        SceneManager.LoadScene(level);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Application.Quit(); // só funciona no jogo exportado
    }
}