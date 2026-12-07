using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Vector2 patrolOffset = new Vector2(4f, 0f); // Quanto ele vai andar a partir do início
    public float speed = 2.5f;

    private Vector3 startPos;
    private Vector3 endPos;
    private Vector3 targetPos;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;
        endPos = startPos + (Vector3)patrolOffset;
        targetPos = endPos;
    }

    void Update()
    {
        Vector3 prevPos = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        // Virar o drone dependendo da direção
        if (sr != null && Mathf.Abs(transform.position.x - prevPos.x) > 0.001f)
            sr.flipX = transform.position.x < prevPos.x;

        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
            targetPos = (targetPos == endPos) ? startPos : endPos;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 origin = Application.isPlaying ? startPos : transform.position;
        Gizmos.DrawLine(origin, origin + (Vector3)patrolOffset);
    }
}