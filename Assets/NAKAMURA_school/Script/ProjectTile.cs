using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("弾設定")]
    public float speed = 10f;
    public int damage = 20;
    public float lifeTime = 3f;

    [Header("発射クールタイム")]
    public float coolTime = 1.0f;

    private float dir = 1f;
    private GameObject owner;

    public void Initialize(float direction, GameObject shooter)
    {
        dir = direction;
        owner = shooter;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position +=
            Vector3.right * dir * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (owner != null)
        {
            Transform ownerRoot = owner.transform.root;

            if (col.transform.root == ownerRoot)
            {
                Debug.Log(
                    "OWNER HIT 無視 : " +
                    col.name
                );

                return;
            }
        }

        if (col.CompareTag("Player"))
        {
            Player_Health hp =
                col.GetComponent<Player_Health>();

            if (hp != null)
            {
                hp.TakeDamage(damage);

                Debug.Log(
                    "Projectile Hit : " +
                    col.name
                );
            }

            Destroy(gameObject);
        }
    }
}
/*using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("弾設定")]
    public float speed = 10f;
    public int damage = 20;
    public float lifeTime = 3f;

    [Header("発射クールタイム")]
    public float coolTime = 1.0f;   // インスペクターで変更可能

    private float dir = 1f;
    private GameObject owner;

    private IgnoreParentCollision ignore;

    private void Awake()
    {
        ignore =
            GetComponent<IgnoreParentCollision>();
    }
    public void Initialize(float direction, GameObject shooter)
    {
        dir = direction;
        owner = shooter;

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position +=
            Vector3.right * dir * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // 発射した本人には当たらない
        if (col.gameObject == owner)
            return;

        // ガードは無視
        if (col.transform.root.gameObject == owner)
            return;

        //--------------

        if (col.CompareTag("Player"))
        {
            Player_Health hp = col.GetComponent<Player_Health>();

            if (hp != null)
            {
                hp.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }


}*/