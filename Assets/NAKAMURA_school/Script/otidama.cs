using UnityEngine;

public class OtiDama : MonoBehaviour
{
    [Header("移動")]
    public float fallSpeed = 8f;
    public float groundSpeed = 5f;

    [Header("ダメージ")]
    public int damage = 520;

    [Header("寿命")]
    public float lifeTime = 5f;

    [Header("地面判定")]
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.2f;

    private float dir = 1f;
    private GameObject owner;
    private bool grounded = false;

    public void Initialize(float direction, GameObject shooter)
    {
        dir = direction;
        owner = shooter;

        SpriteRenderer sr =
            GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.flipX = dir < 0;
        }

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (!grounded)
        {
            transform.position +=
                new Vector3(
                    dir * groundSpeed,
                    -fallSpeed,
                    0f
                ) * Time.deltaTime;

            CheckGround();
        }
        else
        {
            transform.position +=
                Vector3.right *
                dir *
                groundSpeed *
                Time.deltaTime;
        }
    }

    void CheckGround()
    {
        RaycastHit2D hit =
            Physics2D.Raycast(
                transform.position,
                Vector2.down,
                groundCheckDistance,
                groundLayer
            );

        if (hit.collider != null)
        {
            grounded = true;
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // 発射した本人には当たらない
        if (col.gameObject == owner)
            return;

        // 発射した本人の子オブジェクトにも当たらない
        if (col.transform.root.gameObject == owner)
            return;

        Player_Health hp =
            col.GetComponent<Player_Health>();

        if (hp == null)
        {
            hp =
                col.GetComponentInParent<Player_Health>();
        }

        if (hp != null)
        {
            hp.TakeDamage(damage);

            Destroy(gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawLine(
            transform.position,
            transform.position +
            Vector3.down *
            groundCheckDistance
        );
    }
}