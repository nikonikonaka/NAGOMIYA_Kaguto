

using UnityEngine;
using UnityEngine.InputSystem;

public class Player1_con : MonoBehaviour, IPlayerController
{
    public float moveSpeed = 5f;
    public float jumpPower = 7f;

    [Header("攻撃")]
    public float dashSpeed = 6f;
    public float dashTime = 1.0f;
    public int attackDamage = 10;

    [Header("SE")]
    public AudioClip dashSE;

    [Header("SE")]
    [SerializeField] private AudioClip landingSE;

    private bool wasGrounded;

    [HideInInspector]
    public bool knockback = false;

    private bool isAttacking = false;
    private float attackTimer = 0f;
    private bool airDashUsed = false;

    // レンジ用操作ロック
    [HideInInspector]
    public bool lockControl = false;
    private float lockTimer = 0.5f;

    public Gamepad myPad;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private AudioSource audioSource;

    private float moveInput;
    private bool isGrounded;
    private bool joined = false;

    private bool countdownLocked = false;//!!

    private bool jumped = false;

    public GroundCheck groundCheck;

    Gamepad IPlayerController.myPad
    {
        get { return myPad; }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        joined = false;
        myPad = null;
        moveInput = 0f;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        wasGrounded = IsGrounded();
    }

    // Joycon.cs から1P用コントローラーを受け取る
    public void SetPad(Gamepad pad)
    {
        if (pad == null) return;
        if (joined) return;

        myPad = pad;
        joined = true;

        Debug.Log(
            "[1P] コントローラー登録: " +
            myPad.displayName +
            " / ID=" + myPad.deviceId
        );
    }

    void Update()
    {
        if (!joined || myPad == null)
            return;

        if (countdownLocked)
        {
            moveInput = 0f;
            return;
        }//!!

        if (lockControl)
        {
            lockTimer -= Time.deltaTime;
            moveInput = 0f;

            if (lockTimer <= 0f)
            {
                lockControl = false;
                lockTimer = 0.1f;
            }

            return;
        }

        // 左スティック
        moveInput = myPad.leftStick.x.ReadValue();

        // ジャンプ
        if (myPad.buttonSouth.wasPressedThisFrame && isGrounded )
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpPower
            );

            isGrounded = false;
            airDashUsed = false;

            jumped = true; // ジャンプした

            wasGrounded = false;  // ←追加
            return;   // このフレームでは着地判定しない
        }

        // Bボタンで突進
        /* if (myPad.buttonEast.wasPressedThisFrame && !isAttacking)
         {
             // 地上
             if (isGrounded)
             {
                 isAttacking = true;
                 attackTimer = dashTime;

                 if (dashSE != null && audioSource != null)
                 {
                     audioSource.PlayOneShot(dashSE);
                 }
             }
             // 空中は1回だけ
             else if (!airDashUsed)
             {
                 isAttacking = true;
                 attackTimer = dashTime;
                 airDashUsed = true;

                 if (dashSE != null && audioSource != null)
                 {
                     audioSource.PlayOneShot(dashSE);
                 }
             }
         }*/

        // 向き
        if (moveInput > 0.1f)
        {
            sr.flipX = false;
        }
        else if (moveInput < -0.1f)
        {
            sr.flipX = true;
        }

        // 着地SE
        /*bool groundedNow =
    IsGrounded() || IsGroundedPure();

        if (jumped && !wasGrounded && groundedNow)
        {
            if (audioSource != null && landingSE != null)
            {
              //  audioSource.PlayOneShot(landingSE);
            }

            jumped = false;
        }

        wasGrounded = groundedNow;*/
    }

    public bool IsFacingLeft()
    {
        return sr != null && sr.flipX;
    }

    public void EndKnockback()
    {
        knockback = false;
    }
    void FixedUpdate()
    {
        if (!joined || myPad == null)
            return;

        if (countdownLocked)
        {
            moveInput = 0f;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (knockback)
        {
            Debug.Log("P1 knockback = TRUE");

            if (!lockControl)
            {
                lockControl = true;
            }

            lockTimer = 0.1f;
            knockback = false; // 強制解除

            return;
        }

        if (lockControl)
        {
            Debug.Log("P1 lockControl = TRUE");
            return;
        }

        /*void FixedUpdate()
        {
            if (!joined || myPad == null)
            {
                return;
            }*/

        // 突進中
        if (isAttacking)
        {
            attackTimer -= Time.fixedDeltaTime;

            float dir = sr.flipX ? -1f : 1f;

            rb.linearVelocity = new Vector2(
                dir * dashSpeed,
                rb.linearVelocity.y
            );

            if (attackTimer <= 0f)
            {
                isAttacking = false;
            }

            return;
        }

        // 通常移動
        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void OnCollisionStay2D(Collision2D col)
    {
        foreach (ContactPoint2D point in col.contacts)
        {
            if (point.normal.y > 0.5f)
            {
                isGrounded = true;
                airDashUsed = false;
               // lockControl = false;
                return;
            }
        }

        isGrounded = false;
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            if (jumped)
            {
                audioSource.PlayOneShot(landingSE);
                jumped = false;
            }
        }
    }

    public bool IsGroundedPure()
    {
        return isGrounded;
    }//new
    public bool IsGrounded()
    {
        return groundCheck != null &&
               groundCheck.isGround ;


    }
    public void StartLock(float time)
    {
        lockControl = true;
        lockTimer = time;
        moveInput = 0f;
    }

    public void CountdownLock()
    {
        countdownLocked = true;
    }

    public void CountdownUnlock()
    {
        countdownLocked = false;
    }
}