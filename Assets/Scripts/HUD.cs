using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private TMP_Text gemsText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;

    void Start()
    {
        // Passa a "escutar" o GameManager
        GameManager.Instance.OnStatsChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        // Para de escutar quando a HUD é destruída (ex.: troca de fase)
        if (GameManager.Instance != null)
            GameManager.Instance.OnStatsChanged -= Refresh;
    }

    void Refresh()
    {
        var gm = GameManager.Instance;
        gemsText.text  = $"Cerejas: {gm.Gems}";
        scoreText.text = $"Pontos: {gm.Score}";
        livesText.text = $"Vidas: {gm.Lives}";
    }
}