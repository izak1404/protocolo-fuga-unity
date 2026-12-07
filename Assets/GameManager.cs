using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Configurações")]
    public int lives = 3;
    public string nextSceneName; // Nome da próxima fase a ser carregada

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
        // Conta quantas chaves existem na fase atual
        totalKeys = GameObject.FindGameObjectsWithTag("Key").Length;
        Debug.Log("Chaves necessárias: " + totalKeys);
    }

    public void CollectKey()
    {
        keysCollected++;
        Debug.Log("Chaves pegas: " + keysCollected + "/" + totalKeys);

        if (keysCollected >= totalKeys)
        {
            Debug.Log("Todas as chaves coletadas! Porta aberta.");
            ExitDoor door = FindFirstObjectByType<ExitDoor>(); // Na Unity 6, para anteriores use FindObjectOfType
            if (door != null) door.Unlock();
        }
    }

    public void LoseLife()
    {
        lives--;
        Debug.Log("Vidas restantes: " + lives);

        if (lives <= 0)
        {
            Debug.Log("Fim de Jogo!");
            RestartLevel();
        }
    }

    public void TryFinishLevel()
    {
        if (keysCollected < totalKeys) return;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.Log("Parabéns! Você concluiu o jogo!");
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}