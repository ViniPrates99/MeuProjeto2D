using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int startingLives = 3;
    [SerializeField] private float gameOverDelay = 1.5f;

    public int Score { get; private set; }
    public int Gems  { get; private set; }
    public int Lives { get; private set; }
    public bool IsGameOver { get; private set; }
    public string LastLevel { get; private set; }   // fase onde o jogador perdeu

    public event Action OnStatsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Lives = startingLives;
    }

    public void AddCollectible(int points)
    {
        Gems++;
        Score += points;
        OnStatsChanged?.Invoke();
    }

    public void AddScore(int points)
    {
        Score += points;
        OnStatsChanged?.Invoke();
    }

    public void LoseLife()
    {
        if (IsGameOver) return;

        Lives--;
        OnStatsChanged?.Invoke();

        if (Lives <= 0)
            StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        IsGameOver = true;
        LastLevel = SceneManager.GetActiveScene().name;
        yield return new WaitForSeconds(gameOverDelay);
        SceneManager.LoadScene("GameOver");
    }

    public void ResetStats()
    {
        Score = 0;
        Gems = 0;
        Lives = startingLives;
        IsGameOver = false;
        OnStatsChanged?.Invoke();
    }
}