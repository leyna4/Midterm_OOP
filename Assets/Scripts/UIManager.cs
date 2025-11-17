using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI timerText;
    public AudioSource audioSource;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateScore(int score)
    {
        if (scoreText) scoreText.text = "Score: " + score;
    }

    public void UpdateHealth(int health)
    {
        if (healthText) healthText.text = "Health: " + health;
    }

    public void UpdateTimer(float time)
    {
        if (timerText) timerText.text = "Time: " + Mathf.CeilToInt(time).ToString();
    }

    public void PlayPickupSound(AudioClip clip)
    {
        if (audioSource && clip) audioSource.PlayOneShot(clip);
    }
}

