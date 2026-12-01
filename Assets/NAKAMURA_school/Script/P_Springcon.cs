using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class P_Springcon : MonoBehaviour
{
    [Header("画像")]
    public GameObject defaultImage;
    public GameObject spinImage;

    [Header("オーラ")]
    public GameObject auraObject;

    [Header("SE")]
    public AudioSource audioSource;
    

    [Header("プレイヤー")]
    public Player1_con player;

    [Header("通常突進")]
    public float attackTime = 1f;
    public int damage = 20;

    [Header("速度")]
    public float baseSpeed = 5f;
    public float auraSpeed = 1f;

    [Header("オーラ設定")]
    public int maxAura = 10;
    public float auraResetTime = 3f;

    [Header("スクリューアタック")]
    public float screwPowerX = 15f;
    public float screwPowerY = 10f;
    public float screwTime = 0.5f;
    public int screwDamage = 30;

    [Header("回転")]
    public float spinSpeed = 1080f;

    private int auraCount = 0;
    private float auraTimer = 0f;

    private bool attacking = false;
    private bool screwAttacking = false;

    private float timer;

    private Rigidbody2D rb;

    private float attackDirection;
    private float attackVelocity;
    private AudioClip dashSE;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        ShowImage(defaultImage);

        if (auraObject != null)
        {
            SetAuraAlpha(0f);
        }
    }

    void Update()
    {
        UpdateDirection();

        if (player == null || player.myPad == null)
            return;

        // スクリュー中回転
        if (screwAttacking)
        {
            transform.Rotate(
                0f,
                0f,
                spinSpeed * Time.deltaTime
            );
        }

        // 空中X → スクリューアタック
        if (!player.IsGroundedPure() &&
            player.myPad.buttonNorth.wasPressedThisFrame &&
            !attacking)
        {
            StartScrewAttack();
        }
        // 地上X → オーラ
        else if (player.IsGroundedPure() &&
                 player.myPad.buttonWest.wasPressedThisFrame)
        {
            auraCount++;

            if (auraCount > maxAura)
                auraCount = maxAura;

            auraTimer = auraResetTime;

            SetAuraAlpha(
                (float)auraCount / maxAura
            );
        }

        // Bで通常突進
        if (!attacking &&
           player.myPad.buttonEast.wasPressedThisFrame)
        {
            float stick =
                player.myPad.leftStick.x.ReadValue();

            // スティック入ってる
            if (Mathf.Abs(stick) > 0.1f)
            {
                if ( audioSource != null)
                {
                    audioSource.Play();
                }
                StartAttack();
            }
            // Bだけ
            else
            {
                StartSpinOnly();
            }
        }

        // オーラ消滅
        if (auraCount > 0)
        {
            auraTimer -= Time.deltaTime;
            
            if (auraTimer <= 0f)
            {
                auraCount = 0;
                SetAuraAlpha(0f);
            }
        }

        // 突進攻撃終了
        if (attacking)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                attacking = false;
                screwAttacking = false;

                player.lockControl = false;

            

                rb.linearVelocity =
                    new Vector2(
                        0f,
                        rb.linearVelocity.y
                    );

                ShowImage(defaultImage);

                auraCount = 0;
                SetAuraAlpha(0f);
            }
        }
    }

    void FixedUpdate()
    {
        if (!attacking)
            return;

        if (screwAttacking)
        {
            rb.linearVelocity =
                new Vector2(
                    attackDirection * screwPowerX,
                    screwPowerY
                );
            player.lockControl = false;
            return;
        }

        rb.linearVelocity =
            new Vector2(
                attackDirection * attackVelocity,
                rb.linearVelocity.y
            );

        Debug.Log(attackVelocity);
    }
    //回転オンリー
    public void StartSpinOnly()
    {
        attacking = true;
        screwAttacking = false;

        attackDirection = 0f;
        attackVelocity = 0f;

        timer = attackTime;

        ShowImage(spinImage);

        rb.linearVelocity =
            new Vector2(
                0f,
                rb.linearVelocity.y
            );
    }
    // 通常突進
    public void StartAttack()
    {
        attacking = true;
        screwAttacking = false;

        player.StartLock(attackTime);

        timer = attackTime;

        ShowImage(spinImage);

        float stick =
            player.myPad.leftStick.x.ReadValue();

        attackDirection =
            Mathf.Sign(stick);

        attackVelocity =
            baseSpeed +
            auraCount * auraSpeed;

        
    }

    // スクリューアタック
    public void StartScrewAttack()
    {
        attacking = true;
        screwAttacking = true;

        timer = screwTime;

        ShowImage(spinImage);

        attackDirection =
            player.IsFacingLeft()
            ? -1f
            : 1f;

        rb.linearVelocity =
            new Vector2(
                attackDirection * screwPowerX,
                screwPowerY
            );
    }

    void SetAuraAlpha(float alpha)
    {
        if (auraObject == null)
            return;

        SpriteRenderer sr =
            auraObject.GetComponent<SpriteRenderer>();

        if (sr == null)
            return;

        Color c = sr.color;
        c.a = alpha;
        sr.color = c;

        auraObject.transform.localScale =
            Vector3.one * (1f + alpha);
    }

    void UpdateDirection()
    {
        if (player == null)
            return;

        bool flip =
            player.IsFacingLeft();

        SetFlip(defaultImage, flip);
        SetFlip(spinImage, flip);
        SetFlip(auraObject, flip);
    }

    void SetFlip(GameObject obj, bool flip)
    {
        if (obj == null)
            return;

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.flipX = flip;
        }
    }

    void ShowImage(GameObject target)
    {
        SetVisible(defaultImage, false);
        SetVisible(spinImage, false);

        SetVisible(target, true);
    }

    void SetVisible(GameObject obj, bool visible)
    {
        if (obj == null)
            return;

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.enabled = visible;
        }
    }

    public void UsestartAttack()
    {
        StartAttack();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!attacking)
            return;

        if (col.gameObject.CompareTag("Player"))
        {
            Player_Health hp =
                col.gameObject.GetComponent<Player_Health>();

            if (hp != null)
            {
                int finalDamage;

                if (screwAttacking)
                {
                    finalDamage = screwDamage;
                }
                else
                {
                    finalDamage =
                        damage +
                        auraCount * 15;
                }

                hp.TakeDamage(finalDamage);

              
            }
        }
    }
}

/*using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class P_Springcon : MonoBehaviour
{
    [Header("画像")]
    public GameObject defaultImage;
    public GameObject spinImage;

    [Header("プレイヤー")]
    public Player1_con player;

    [Header("攻撃")]
    public float moveSpeed = 8f;
    public float attackTime = 1f;
    public int damage = 20;

    private bool attacking = false;
    private float timer;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        ShowImage(defaultImage);
    }

    void Update()
    {
        if (player == null || player.myPad == null)
            return;

        UpdateDirection();

        // B + 左右
        if (!attacking &&
            player.myPad.buttonEast.wasPressedThisFrame &&
            Mathf.Abs(player.myPad.leftStick.x.ReadValue()) > 0.3f)
        {
            StartAttack();
        }

        if (attacking)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                attacking = false;

                ShowImage(defaultImage);
            }
        }
    }

    public void StartAttack()
    {
        attacking = true;
        timer = attackTime;

        ShowImage(spinImage);

        // 毎回最初から再生
        Animator anim = spinImage.GetComponent<Animator>();

        if (anim != null)
        {
            anim.Play("Spring", 0, 0f);
            anim.Update(0f);
        }
    }

    void FixedUpdate()
    {
        if (!attacking)
            return;

        float dir =
            player.myPad.leftStick.x.ReadValue() > 0
            ? 1f
            : -1f;

        rb.linearVelocity =
            new Vector2(
                dir * moveSpeed,
                rb.linearVelocity.y
            );
    }

    void UpdateDirection()
    {
        if (player == null)
            return;

        bool flip = player.IsFacingLeft();

        SetFlip(defaultImage, flip);
        SetFlip(spinImage, flip);
    }

    void SetFlip(GameObject obj, bool flip)
    {
        if (obj == null)
            return;

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.flipX = flip;
        }
    }

    public void UsestartAttack()
    {
        StartAttack();
    }

    void ShowImage(GameObject target)
    {
        SetVisible(defaultImage, false);
        SetVisible(spinImage, false);

        SetVisible(target, true);
    }

    void SetVisible(GameObject obj, bool visible)
    {
        if (obj == null)
            return;

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.enabled = visible;
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!attacking)
            return;

        if (col.gameObject.CompareTag("Player"))
        {
            Player_Health hp =
                col.gameObject.GetComponent<Player_Health>();

            if (hp != null)
            {
                hp.TakeDamage(damage);
            }
        }
    }
}*/