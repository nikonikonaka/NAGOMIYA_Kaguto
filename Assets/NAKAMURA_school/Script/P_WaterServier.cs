using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class P_WaterServer : MonoBehaviour
{
    [Header("ƒvƒŒƒCƒ„[")]
    public Player1_con player;

    [Header("…—Ê‰æ‘œ")]
    public GameObject waterLv4;
    public GameObject waterLv3;
    public GameObject waterLv2;
    public GameObject waterLv1;
    public GameObject waterEmpty;

    [Header("…UŒ‚‰æ‘œ")]
    public GameObject waterAnim;

    [Header("…—Ê")]
    public int maxWater = 100;
    public int waterCost = 10;

    [Header("UŒ‚ŠÔ")]
    public float attackTime = 0.4f;

    [Header("…‰æ‘œˆÊ’u")]
    public Vector2 waterOffset =
        new Vector2(1.5f, 0f);

    [Header("UŒ‚”ÍˆÍ")]
    public Vector2 attackOffset =
        new Vector2(1.5f, 0f);

    public Vector2 attackSize =
        new Vector2(3f, 1.5f);

    [Header("ƒ_ƒ[ƒW")]
    public int minDamage = 20;
    public int maxDamage = 80;

    [Header("‚Á”ò‚Î‚µ")]
    public float minForce = 10f;
    public float maxForce = 35f;
    public float attackUpForce = 5f;

    // =========================
    // …ƒWƒƒƒ“ƒv
    // =========================

    [Header("…ƒWƒƒƒ“ƒv")]
    public int waterJumpCost = 20;

    [Header("’ÊíƒWƒƒƒ“ƒv—Í")]
    public float normalJumpPower = 15f;

    [Header("…ƒWƒƒƒ“ƒv”{—¦")]
    public float waterJumpMultiplier = 2f;

    [Header("‰ºŒü‚«…‰æ‘œˆÊ’u")]
    public Vector2 downWaterOffset =
        new Vector2(0f, -1.5f);

    [Header("‰ºŒü‚«UŒ‚”ÍˆÍ")]
    public Vector2 downAttackOffset =
        new Vector2(0f, -1.5f);

    public Vector2 downAttackSize =
        new Vector2(1.5f, 3f);

    // =========================

    private int currentWater;

    private bool attacking;
    private bool downAttacking;

    private float attackTimer;
    private float attackDirection;

    private bool wasLRPressed;

    private HashSet<Player_Health> hitPlayers =
        new HashSet<Player_Health>();

    void Start()
    {
        currentWater = maxWater;

        UpdateTankImage();

        if (waterAnim != null)
        {
            waterAnim.SetActive(false);
        }
    }

    void Update()
    {
        UpdateDirection();

        if (player == null)
            return;

        if (player.myPad == null)
        {
            wasLRPressed = false;
            return;
        }

        // =========================
        // L + R “¯‰Ÿ‚µ
        // =========================

        bool lrPressed =
            player.myPad.leftShoulder.isPressed &&
            player.myPad.rightShoulder.isPressed;

        if (lrPressed &&
            !wasLRPressed &&
            !attacking)
        {
            StartWaterJump();
        }

        wasLRPressed = lrPressed;

        // =========================
        // ’Êí…UŒ‚
        // =========================

        if (!attacking &&
            player.myPad.buttonEast.wasPressedThisFrame)
        {
            StartWaterAttack();
        }

        // =========================
        // UŒ‚ˆ—
        // =========================

        if (attacking)
        {
            attackTimer -= Time.deltaTime;

            CheckAttackHit();

            if (attackTimer <= 0f)
            {
                EndAttack();
            }
        }
    }

    // =========================
    // ’Êí…UŒ‚
    // =========================

    void StartWaterAttack()
    {
        if (currentWater <= 0)
            return;

        attacking = true;
        downAttacking = false;

        attackTimer = attackTime;

        hitPlayers.Clear();

        bool left =
            player.IsFacingLeft();

        attackDirection =
            left ? -1f : 1f;

        currentWater -= waterCost;

        if (currentWater < 0)
        {
            currentWater = 0;
        }

        UpdateTankImage();

        if (waterAnim != null)
        {
            Vector2 pos =
                waterAnim.transform.localPosition;

            pos.x =
                left
                ? Mathf.Abs(waterOffset.x)
                : -Mathf.Abs(waterOffset.x);

            pos.y = waterOffset.y;

            waterAnim.transform.localPosition = pos;

            waterAnim.transform.localRotation =
                Quaternion.identity;

            SetFlip(waterAnim, left);

            waterAnim.SetActive(true);
        }
    }

    // =========================
    // …ƒWƒƒƒ“ƒv
    // =========================

    void StartWaterJump()
    {
        // ‹ó’†‚Å‚Í…ƒWƒƒƒ“ƒv‚Å‚«‚È‚¢
        if (!player.IsGroundedPure())
            return;

        // …‚ª20–¢–‚È‚ç”­“®‚µ‚È‚¢
        if (currentWater < waterJumpCost)
            return;

        attacking = true;
        downAttacking = true;

        attackTimer = attackTime;

        hitPlayers.Clear();

        // …20Á”ï
        currentWater -= waterJumpCost;

        UpdateTankImage();

        // =========================
        // ƒWƒƒƒ“ƒv—Í2”{
        // =========================

        Rigidbody2D rb =
            player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity =
                new Vector2(
                    rb.linearVelocity.x,
                    normalJumpPower * waterJumpMultiplier
                );
        }

        // =========================
        // …‰æ‘œ‚ğ‰ºŒü‚«‚É•\¦
        // =========================

        if (waterAnim != null)
        {
            waterAnim.transform.localPosition =
                downWaterOffset;

            // ‰ºŒü‚«90“x‰ñ“]
            waterAnim.transform.localRotation =
                Quaternion.Euler(0f, 0f, -90f);

            // ¶‰E”½“]‚ğ‰ğœ
            SetFlip(waterAnim, false);

            waterAnim.SetActive(true);
        }
    }

    // =========================
    // UŒ‚I—¹
    // =========================

    void EndAttack()
    {
        attacking = false;
        downAttacking = false;

        if (waterAnim != null)
        {
            waterAnim.SetActive(false);

            waterAnim.transform.localRotation =
                Quaternion.identity;
        }

        UpdateTankImage();
    }

    // =========================
    // UŒ‚”»’è
    // =========================

    void CheckAttackHit()
    {
        Vector2 center;
        Vector2 size;

        // ‰ºŒü‚«…UŒ‚
        if (downAttacking)
        {
            center =
                (Vector2)transform.position +
                downAttackOffset;

            size = downAttackSize;
        }
        else
        {
            center =
                (Vector2)transform.position +
                new Vector2(
                    attackOffset.x * attackDirection,
                    attackOffset.y
                );

            size = attackSize;
        }

        Collider2D[] hits =
            Physics2D.OverlapBoxAll(
                center,
                size,
                0f
            );

        foreach (Collider2D hit in hits)
        {
            Player_Health hp =
                hit.GetComponentInParent<Player_Health>();

            if (hp == null)
                continue;

            Player1_con myP1 =
                GetComponent<Player1_con>();

            Player2_con myP2 =
                GetComponent<Player2_con>();

            Player1_con targetP1 =
                hit.GetComponentInParent<Player1_con>();

            Player2_con targetP2 =
                hit.GetComponentInParent<Player2_con>();

            // ©•ª‚É‚Í“–‚Ä‚È‚¢
            if (
                (myP1 != null && targetP1 == myP1) ||
                (myP2 != null && targetP2 == myP2) ||
                hp.transform.root == player.transform.root
            )
            {
                continue;
            }

            if (hitPlayers.Contains(hp))
                continue;

            hitPlayers.Add(hp);

            float ratio =
                maxWater > 0
                ? (float)currentWater / maxWater
                : 0f;

            int damage =
                Mathf.RoundToInt(
                    Mathf.Lerp(
                        minDamage,
                        maxDamage,
                        ratio
                    )
                );

            hp.TakeDamage(damage);

            Rigidbody2D rb =
                hp.GetComponent<Rigidbody2D>();

            if (rb == null)
            {
                rb =
                    hp.GetComponentInParent<Rigidbody2D>();
            }

            if (rb != null)
            {
                float force =
                    Mathf.Lerp(
                        minForce,
                        maxForce,
                        ratio
                    );

                if (downAttacking)
                {
                    // ‰ºŒü‚«…UŒ‚‚Ì‚Á”ò‚Î‚µ
                    rb.linearVelocity =
                        new Vector2(
                            0f,
                            -force
                        );
                }
                else
                {
                    // ’Êí…UŒ‚‚Ì‚Á”ò‚Î‚µ
                    rb.linearVelocity =
                        new Vector2(
                            attackDirection * force,
                            attackUpForce
                        );
                }
            }
        }
    }

    // =========================
    // Œü‚«XV
    // =========================

    void UpdateDirection()
    {
        if (player == null)
            return;

        bool flip =
            player.IsFacingLeft();

        SetFlip(waterLv4, flip);
        SetFlip(waterLv3, flip);
        SetFlip(waterLv2, flip);
        SetFlip(waterLv1, flip);
        SetFlip(waterEmpty, flip);
    }

    void SetFlip(
        GameObject obj,
        bool flip)
    {
        if (obj == null)
            return;

        Vector3 scale =
            obj.transform.localScale;

        scale.x =
            flip
            ? -Mathf.Abs(scale.x)
            : Mathf.Abs(scale.x);

        obj.transform.localScale = scale;
    }

    // =========================
    // …—Ê‰æ‘œ
    // =========================

    void HideAllTankImages()
    {
        if (waterLv4 != null)
            waterLv4.SetActive(false);

        if (waterLv3 != null)
            waterLv3.SetActive(false);

        if (waterLv2 != null)
            waterLv2.SetActive(false);

        if (waterLv1 != null)
            waterLv1.SetActive(false);

        if (waterEmpty != null)
            waterEmpty.SetActive(false);
    }

    void UpdateTankImage()
    {
        HideAllTankImages();

        float ratio =
            maxWater > 0
            ? (float)currentWater / maxWater
            : 0f;

        if (ratio > 0.75f)
        {
            if (waterLv4 != null)
                waterLv4.SetActive(true);
        }
        else if (ratio > 0.5f)
        {
            if (waterLv3 != null)
                waterLv3.SetActive(true);
        }
        else if (ratio > 0.25f)
        {
            if (waterLv2 != null)
                waterLv2.SetActive(true);
        }
        else if (ratio > 0f)
        {
            if (waterLv1 != null)
                waterLv1.SetActive(true);
        }
        else
        {
            if (waterEmpty != null)
                waterEmpty.SetActive(true);
        }
    }

    // =========================
    // …•â[
    // =========================

    public void RefillWater()
    {
        currentWater = maxWater;
        UpdateTankImage();
    }

    public void AddWater(int amount)
    {
        currentWater += amount;

        currentWater =
            Mathf.Clamp(currentWater, 0, maxWater);

        UpdateTankImage();
    }

    public bool UseWater(int amount)
    {
        if (currentWater < amount)
        {
            return false;
        }

        currentWater -= amount;

        UpdateTankImage();

        return true;
    }

    // =========================
    // UŒ‚”ÍˆÍ•\¦
    // =========================

    void OnDrawGizmosSelected()
    {
        if (player == null)
            return;

        Gizmos.color = Color.cyan;

        float dir =
            player.IsFacingLeft()
            ? -1f
            : 1f;

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                attackOffset.x * dir,
                attackOffset.y
            );

        Gizmos.DrawWireCube(
            center,
            attackSize
        );

        // ‰ºŒü‚«UŒ‚”ÍˆÍ
        Gizmos.color = Color.blue;

        Vector2 downCenter =
            (Vector2)transform.position +
            downAttackOffset;

        Gizmos.DrawWireCube(
            downCenter,
            downAttackSize
        );
    }
}
/*using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class P_WaterServer : MonoBehaviour
{
    [Header("ƒvƒŒƒCƒ„[")]
    public Player1_con player;

    [Header("…—Ê‰æ‘œ")]
    public GameObject waterLv4;
    public GameObject waterLv3;
    public GameObject waterLv2;
    public GameObject waterLv1;
    public GameObject waterEmpty;

    [Header("…UŒ‚‰æ‘œ")]
    public GameObject waterAnim;

    [Header("…—Ê")]
    public int maxWater = 100;
    public int waterCost = 10;

    [Header("UŒ‚ŠÔ")]
    public float attackTime = 0.4f;

    [Header("…‰æ‘œˆÊ’u")]
    public Vector2 waterOffset =
        new Vector2(1.5f, 0f);

    [Header("UŒ‚”ÍˆÍ")]
    public Vector2 attackOffset =
        new Vector2(1.5f, 0f);

    public Vector2 attackSize =
        new Vector2(3f, 1.5f);

    [Header("ƒ_ƒ[ƒW")]
    public int minDamage = 20;
    public int maxDamage = 80;

    [Header("‚Á”ò‚Î‚µ")]
    public float minForce = 10f;
    public float maxForce = 35f;
    public float attackUpForce = 5f;

    private int currentWater;

    private bool attacking;
    private float attackTimer;
    private float attackDirection;

    private HashSet<Player_Health> hitPlayers =
        new HashSet<Player_Health>();

    void Start()
    {
        currentWater = maxWater;

        UpdateTankImage();

        if (waterAnim != null)
        {
            waterAnim.SetActive(false);
        }
    }

    void Update()
    {
        UpdateDirection();

        if (player == null)
            return;

        if (player.myPad == null)
            return;

        if (!attacking &&
            player.myPad.buttonEast.wasPressedThisFrame)
        {
            StartWaterAttack();
        }

        if (attacking)
        {
            attackTimer -= Time.deltaTime;

            CheckAttackHit();

            if (attackTimer <= 0f)
            {
                EndAttack();
            }
        }
    }

    void StartWaterAttack()
    {
        if (currentWater <= 0)
            return;

        attacking = true;

        attackTimer = attackTime;

        hitPlayers.Clear();

        bool left =
            player.IsFacingLeft();

        attackDirection =
            left ? -1f : 1f;

        currentWater -= waterCost;

        if (currentWater < 0)
        {
            currentWater = 0;
        }

        UpdateTankImage();

        if (waterAnim != null)
        {
            Vector2 pos =
                waterAnim.transform.localPosition;

            pos.x =
                left
                ? Mathf.Abs(waterOffset.x)
                : -Mathf.Abs(waterOffset.x);

            pos.y = waterOffset.y;

            waterAnim.transform.localPosition =
                pos;

            SetFlip(
                waterAnim,
                left
            );

            waterAnim.SetActive(true);
        }
    }

    void EndAttack()
    {
        attacking = false;

        if (waterAnim != null)
        {
            waterAnim.SetActive(false);
        }

        UpdateTankImage();
    }

    void CheckAttackHit()
    {
     


        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                attackOffset.x * attackDirection,
                attackOffset.y
            );

        Collider2D[] hits =
            Physics2D.OverlapBoxAll(
                center,
                attackSize,
                0f
            );

        foreach (Collider2D hit in hits)
        {
            Player_Health hp =
                hit.GetComponentInParent<Player_Health>();

            if (hp == null)
                continue;

            Player1_con myP1 =
                GetComponent<Player1_con>();

            Player2_con myP2 =
                GetComponent<Player2_con>();

            Player1_con targetP1 =
                hit.GetComponentInParent<Player1_con>();

            Player2_con targetP2 =
                hit.GetComponentInParent<Player2_con>();


            if (
                (myP1 != null && targetP1 == myP1) ||
                (myP2 != null && targetP2 == myP2)
            )
            {
                continue;
            }

            if (hitPlayers.Contains(hp))
                continue;

            hitPlayers.Add(hp);

            float ratio =
                (float)currentWater /
                maxWater;

            int damage =
                Mathf.RoundToInt(
                    Mathf.Lerp(
                        minDamage,
                        maxDamage,
                        ratio
                    )
                );

            hp.TakeDamage(damage);

            Rigidbody2D rb =
                hp.GetComponent<Rigidbody2D>();

            if (rb == null)
            {
                rb =
                    hp.GetComponentInParent<Rigidbody2D>();
            }

            if (rb != null)
            {
                float force =
                    Mathf.Lerp(
                        minForce,
                        maxForce,
                        ratio);

                rb.linearVelocity =
                    new Vector2(
                        attackDirection * force,
                        attackUpForce
                    );
            }
        }
    }

    void UpdateDirection()
    {
        if (player == null)
            return;

        bool flip =
            player.IsFacingLeft();

        SetFlip(waterLv4, flip);
        SetFlip(waterLv3, flip);
        SetFlip(waterLv2, flip);
        SetFlip(waterLv1, flip);
        SetFlip(waterEmpty, flip);
    }

    void SetFlip(
        GameObject obj,
        bool flip)
    {
        if (obj == null)
            return;

        Vector3 scale =
            obj.transform.localScale;

        scale.x =
            flip
            ? -Mathf.Abs(scale.x)
            : Mathf.Abs(scale.x);

        obj.transform.localScale =
            scale;
    }

    void HideAllTankImages()
    {
        if (waterLv4 != null)
            waterLv4.SetActive(false);

        if (waterLv3 != null)
            waterLv3.SetActive(false);

        if (waterLv2 != null)
            waterLv2.SetActive(false);

        if (waterLv1 != null)
            waterLv1.SetActive(false);

        if (waterEmpty != null)
            waterEmpty.SetActive(false);
    }

    void UpdateTankImage()
    {
        HideAllTankImages();

        float ratio =
            (float)currentWater /
            maxWater;

        if (ratio > 0.75f)
        {
            waterLv4.SetActive(true);
        }
        else if (ratio > 0.5f)
        {
            waterLv3.SetActive(true);
        }
        else if (ratio > 0.25f)
        {
            waterLv2.SetActive(true);
        }
        else if (ratio > 0f)
        {
            waterLv1.SetActive(true);
        }
        else
        {
            waterEmpty.SetActive(true);
        }
    }

    public void RefillWater()
    {
        currentWater = maxWater;
        UpdateTankImage();
    }

    public void AddWater(int amount)
    {
        currentWater += amount;

        if (currentWater > maxWater)
        {
            currentWater = maxWater;
        }

        UpdateTankImage();
    }
    void OnDrawGizmosSelected()
    {
        if (player == null)
            return;

        float dir =
            player.IsFacingLeft()
            ? -1f
            : 1f;

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                attackOffset.x * dir,
                attackOffset.y
            );

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireCube(
            center,
            attackSize
        );
    }

public bool UseWater(int amount)
{
    if (currentWater < amount)
    {
        return false;
    }

    currentWater -= amount;

    UpdateTankImage();

    return true;
}
}*/