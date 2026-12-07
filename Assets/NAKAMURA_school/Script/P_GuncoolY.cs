using UnityEngine;
using UnityEngine.InputSystem;

public class P_GuncoolY : MonoBehaviour
{
    [Header("íe")]
    public GameObject bulletPrefab;

    [Header("î≠éÀå˚")]
    public Transform shotPoint;

    [Header("î≠éÀê›íË")]
    public float coolTime = 0.5f;

    [Header("ï˙ï®ê¸")]
    public float throwPowerX = 4f;
    public float throwPowerY = 7f;

    private float coolTimer = 0f;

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

        // YÉ{É^Éì
        if (pad.buttonNorth.wasPressedThisFrame &&
            coolTimer <= 0f)
        {
            ShootArc();
            coolTimer = coolTime;
        }
    }

    void ShootArc()
    {
        if (bulletPrefab == null)
            return;

        if (shotPoint == null)
        {
            Debug.LogWarning("shotPoint Ç™ñ¢ê›íË");
            return;
        }

 
        if (waterServer == null)
        {
            return;
        }

        if (useWater)
        {
            if (waterServer == null)
                return;

            if (!waterServer.UseWater(consumeAura))
            {
                Debug.Log("êÖïsë´");
                return;
            }
        }

        // íeê∂ê¨

        bool faceLeft = false;

        if (sr != null)
        {
            faceLeft = sr.flipX;
        }

        GameObject bullet = Instantiate(
            bulletPrefab,
            shotPoint.position,
            Quaternion.identity
        );

        IgnoreParentCollision ignore =
    bullet.GetComponent<IgnoreParentCollision>();

        if (ignore != null)
        {
            ignore.SetOwner(gameObject);
        }
        float dir =
            faceLeft ? -1f : 1f;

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

        Projectile proj =
            bullet.GetComponent<Projectile>();

        if (proj != null)
        {
            proj.Initialize(
                dir,
                gameObject
            );
        }

        OtiDama oti =
            bullet.GetComponent<OtiDama>();

        if (oti != null)
        {
            oti.Initialize(
                dir,
                gameObject
            );
        }

        SpriteRenderer bulletSr =
            bullet.GetComponent<SpriteRenderer>();

        if (bulletSr != null)
        {
            bulletSr.flipX = !faceLeft;
        }

        Debug.Log(
            "Arc Shoot " +
            (faceLeft ? "LEFT" : "RIGHT")
        );
    }
}