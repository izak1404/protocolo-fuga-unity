using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Direção Inicial (ex: X=1 horizontal, Y=1 vertical)")]
    public Vector2 moveDirection = new Vector2(1f, 0f);
    public float speed = 2.5f;

    private SpriteRenderer sr;
    private float flipCooldown = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        moveDirection = moveDirection.normalized;
    }

    void Update()
    {
        if (flipCooldown > 0f)
            flipCooldown -= Time.deltaTime;

        transform.Translate(moveDirection * speed * Time.deltaTime);

        if (sr != null && Mathf.Abs(moveDirection.x) > 0.01f)
            sr.flipX = moveDirection.x < 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall") && flipCooldown <= 0f)
        {
            moveDirection = -moveDirection;
            flipCooldown = 0.15f; // Evita ficar preso tremendo na parede
        }
    }
}