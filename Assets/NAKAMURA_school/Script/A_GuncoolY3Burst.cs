using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class P_GuncoolYBurst : MonoBehaviour
{
    [Header("弾")]
    public GameObject bulletPrefab;

    [Header("発射口")]
    public Transform shotPoint;

    [Header("発射設定")]
    public float coolTime = 0.5f;

    [Header("3点バースト")]
    public int burstCount = 3;
    public float burstInterval = 0.1f;

    [Header("放物線")]
    public float throwPowerX = 4f;
    public float throwPowerY = 7f;

    private float coolTimer = 0f;
    private bool isBursting = false;

    private Player1_con p1;
    private Player2_con p2;

    private SpriteRenderer sr;

    [SerializeField]
    private bool useWater = true;

    [SerializeField]
    private P_WaterCharge waterCharge;

    [SerializeField]
    public int consumeAura = 10;

    private P_WaterServer waterServer;

    void Awake()
    {
        p1 = GetComponent<Player1_con>();
        p2 = GetComponent<Player2_con>();

        sr = GetComponent<SpriteRenderer>();

        waterServer = GetComponent<P_WaterServer>();
    }

    void Update()
    {
        if (coolTimer > 0f)
        {
            coolTimer -= Time.deltaTime;
        }

        Gamepad pad = null;

        if (p1 != null)
        {
            pad = p1.myPad;
        }
        else if (p2 != null)
        {
            pad = p2.myPad;
        }

        if (pad == null)
            return;

        // Yボタン
        if (pad.buttonNorth.wasPressedThisFrame &&
            coolTimer <= 0f &&
            !isBursting)
        {
            if (bulletPrefab == null || shotPoint == null)
                return;

            if (useWater && waterServer == null)
                return;

            StartCoroutine(BurstShoot());
        }
    }

    // 3点バースト処理
    IEnumerator BurstShoot()
    {
        isBursting = true;

        for (int i = 0; i < burstCount; i++)
        {
            // 水消費
            if (useWater)
            {
                if (!waterServer.UseWater(consumeAura))
                {
                    Debug.Log("水不足");
                    break;
                }
            }

            ShootArc();

            // 次の弾まで待機
            if (i < burstCount - 1)
            {
                yield return new WaitForSeconds(burstInterval);
            }
        }

        // バースト終了後にクールタイム開始
        coolTimer = coolTime;

        isBursting = false;
    }

    void ShootArc()
    {
        if (bulletPrefab == null)
            return;

        if (shotPoint == null)
        {
            Debug.LogWarning("shotPoint が未設定");
            return;
        }

        // 向き取得
        bool faceLeft = false;

        if (sr != null)
        {
            faceLeft = sr.flipX;
        }

        // 弾生成
        GameObject bullet = Instantiate(
            bulletPrefab,
            shotPoint.position,
            Quaternion.identity
        );

        // 自分との当たり判定を無視
        IgnoreParentCollision ignore =
            bullet.GetComponent<IgnoreParentCollision>();

        if (ignore != null)
        {
            ignore.SetOwner(gameObject);
        }

        float dir = faceLeft ? -1f : 1f;

        // 放物線発射
        Rigidbody2D rb =
            bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity =
                new Vector2(
                    dir * throwPowerX,
                    throwPowerY
                );
        }

        // Projectile初期化
        Projectile proj =
            bullet.GetComponent<Projectile>();

        if (proj != null)
        {
            proj.Initialize(
                dir,
                gameObject
            );
        }

        // OtiDama初期化
        OtiDama oti =
            bullet.GetComponent<OtiDama>();

        if (oti != null)
        {
            oti.Initialize(
                dir,
                gameObject
            );
        }

        // 弾の向き
        SpriteRenderer bulletSr =
            bullet.GetComponent<SpriteRenderer>();

        if (bulletSr != null)
        {
            bulletSr.flipX = !faceLeft;
        }

        Debug.Log(
            "Burst Arc Shoot " +
            (faceLeft ? "LEFT" : "RIGHT")
        );
    }
}