using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    public float moveSpeed = 5f;
    public float dashSpeed = 13f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f;

    [Header("Dano")]
    public float invulnerableTime = 1.2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 moveInput;
    private bool isDashing = false;
    private bool canDash = true;
    private bool isInvulnerable = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Movimento WASD / Setas
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput = moveInput.normalized;

        // Virar o sprite para a direção que está andando
        if (moveInput.x != 0 && sr != null)
            sr.flipX = moveInput.x < 0;

        // Dash com Barra de Espaço
        if (Input.GetKeyDown(KeyCode.Space) && canDash && moveInput.sqrMagnitude > 0.01f)
            StartCoroutine(DoDash());
    }

    void FixedUpdate()
    {
        if (isDashing) return;
        
        // Na Unity 6 usamos linearVelocity, em versões anteriores rb.velocity
        rb.velocity = moveInput * moveSpeed;
    }

    IEnumerator DoDash()
    {
        canDash = false;
        isDashing = true;

        rb.velocity = moveInput * dashSpeed;
        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && !isInvulnerable && !isDashing)
        {
            GameManager.Instance.LoseLife();
            StartCoroutine(InvulnerabilityRoutine());
        }
    }

    IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        for (int i = 0; i < 6; i++)
        {
            if (sr != null) sr.enabled = !sr.enabled; // Piscar o boneco
            yield return new WaitForSeconds(invulnerableTime / 6f);
        }
        if (sr != null) sr.enabled = true;
        isInvulnerable = false;
    }
}