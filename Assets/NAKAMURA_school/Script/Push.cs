using UnityEngine;

public class Push : MonoBehaviour
{
    public float pushPower = 0f;

    private Rigidbody2D rb;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError(
                gameObject.name +
                " ‚É Rigidbody2D ‚ª‚ ‚è‚Ü‚¹‚ñ"
            );
        }
    }


    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D otherRb =
            collision.gameObject.GetComponent<Rigidbody2D>();

        if (otherRb == null)
            return;

        Vector2 dir =
            (otherRb.position - rb.position).normalized;

        rb.MovePosition(
            rb.position - dir * pushPower * Time.fixedDeltaTime
        );

        // “®‚«‚ðƒŠƒZƒbƒg
   //     rb.linearVelocity = Vector2.zero;
      //  rb.angularVelocity = 1f;
    }
}

//‰Ÿ‚µ•Ô‚·
/*using UnityEngine;

public class Push : MonoBehaviour
{
    [SerializeField]
    private float pushDistance = 1.0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Vector2 dir =
            (other.transform.position - transform.position).normalized;

        other.transform.position =
            (Vector2)other.transform.position +
            dir * pushDistance;
    }
}
*/