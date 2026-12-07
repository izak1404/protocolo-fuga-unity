using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Configurações")]
    public int lives = 3;
    public string nextSceneName;

    [Header("UI")]
    public TMP_Text livesText;
    public TMP_Text keysText;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Áudio")]
    public AudioSource sfxSource;
    public AudioClip keyClip;
    public AudioClip hitClip;
    public AudioClip doorClip;

    private int keysCollected = 0;
    private int totalKeys = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Time.timeScale = 1f;
    }

    void Start()
    {
        totalKeys = GameObject.FindGameObjectsWithTag("Key").Length;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (livesText != null) livesText.text = "Vidas: " + lives;
        if (keysText != null) keysText.text = "Cartões: " + keysCollected + "/" + totalKeys;
    }

    public void CollectKey()
    {
        keysCollected++;
        PlaySfx(keyClip);
        UpdateUI();

        if (keysCollected >= totalKeys)
        {
            PlaySfx(doorClip);
            ExitDoor door = FindFirstObjectByType<ExitDoor>();
            if (door != null) door.Unlock();
        }
    }

    public void LoseLife()
    {
        lives--;
        PlaySfx(hitClip);
        UpdateUI();

        if (lives <= 0)
        {
            Time.timeScale = 0f;
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }
    }

    public void TryFinishLevel()
    {
        if (keysCollected < totalKeys) return;

        Time.timeScale = 0f;
        if (victoryPanel != null) victoryPanel.SetActive(true);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            SceneManager.LoadScene("MainMenu");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }
}