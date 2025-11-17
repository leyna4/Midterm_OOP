using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;
    public float gameTime = 60f;
    public bool isPlaying = false;
    public int enemiesRemaining = 0;

    public UIManager uiManager;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // sahnedeki enemy sayýsýný al
        enemiesRemaining = FindObjectsOfType<Enemy>().Length;
        StartGame();
    }

    void Update()
    {
        if (!isPlaying) return;
        gameTime -= Time.deltaTime;
        if (uiManager != null) uiManager.UpdateTimer(gameTime);
        if (gameTime <= 0) EndGame(false);
        if (enemiesRemaining <= 0) EndGame(true);
    }

    public void StartGame()
    {
        isPlaying = true;
        score = 0;
        // gameTime = 60f; // istersen baþlangýç deðeri koru
        if (uiManager != null) uiManager.UpdateScore(score);
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (uiManager != null) uiManager.UpdateScore(score);
    }

    public void RemoveEnemy()
    {
        enemiesRemaining = Mathf.Max(0, enemiesRemaining - 1);
    }

    public bool IsPlaying()
    {
        return isPlaying;
    }

    public void EndGame(bool win)
    {
        isPlaying = false;
        if (win) Debug.Log("You win! Score: " + score);
        else Debug.Log("You lose! Score: " + score);
    }
}
