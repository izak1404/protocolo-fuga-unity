using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public Sprite openSprite; // Arraste a porta aberta aqui no Inspector
    private SpriteRenderer sr;
    private bool isOpen = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Unlock()
    {
        isOpen = true;
        if (sr != null && openSprite != null)
        {
            sr.sprite = openSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpen && other.CompareTag("Player"))
        {
            GameManager.Instance.TryFinishLevel();
        }
    }
}