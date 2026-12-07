using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class P_Fan_consent : MonoBehaviour
{
    [Header("画像")]
    public GameObject defaultImage;
    public GameObject plugImage;

    [Header("プレイヤー")]
    public Player1_con player;

    [Header("攻撃")]
    public int damage = 15;

    public float attackDistance = 1.5f;

    public Vector2 attackSize =
        new Vector2(1.5f, 1.5f);

    public Vector2 attackOffset =
        Vector2.zero;

    [Header("吹っ飛ばし")]
    public float knockBackX = 15f;
    public float knockBackY = 5f;

    public float activeTime = 0.5f;

    bool attacking = false;

    private float lastPressTime = -1f;
    private float doubleClickTime = 0.3f;

    float attackDirection;

    void Start()
    {
        ShowImage(defaultImage);
    }

    void Update()
    {
        UpdateDirection();

        if (player == null ||
            player.myPad == null)
            return;

        if (!player.IsGrounded())
            return;



        if (player.myPad.buttonWest.wasPressedThisFrame && !attacking)
        {
            if (Time.time - lastPressTime <= doubleClickTime)
            {
                StartCoroutine(PlugAttack());
                //StartAttack();
            }

            lastPressTime = Time.time;
        }
    }

    IEnumerator PlugAttack()
    {
        attacking = true;

        player.lockControl = true;

        attackDirection =
            player.IsFacingLeft() ? -1f : 1f;

        ShowImage(plugImage);

        Animator anim =
            plugImage.GetComponent<Animator>();

        if (anim != null)
        {
            anim.Play(0, 0, 0f);
            anim.Update(0f);
        }

        yield return new WaitForSeconds(0.15f);

        Attack();

        yield return new WaitForSeconds(activeTime);

        ShowImage(defaultImage);

        player.lockControl = false;

        attacking = false;
    }

    void Attack()
    {
        bool left =
            player.IsFacingLeft();

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                left
                    ? -Mathf.Abs(attackDistance)
                    : Mathf.Abs(attackDistance),
                0f
            ) +
            attackOffset;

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

            Player1_con targetP1 =
                hit.GetComponentInParent<Player1_con>();

            if (targetP1 == player)
                continue;

            hp.TakeDamage(damage);

            Rigidbody2D rb =
                hit.GetComponentInParent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity =
                    new Vector2(
                        attackDirection * knockBackX,
                        knockBackY
                    );
            }
        }

        Debug.Log("コンセント攻撃！");
    }

    void ShowImage(GameObject target)
    {
        SetVisible(defaultImage, false);
        SetVisible(plugImage, false);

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

    void UpdateDirection()
    {
        if (player == null)
            return;

        bool flip =
            player.IsFacingLeft();

        SetFlip(defaultImage, flip);
        SetFlip(plugImage, flip);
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

    void OnDrawGizmosSelected()
    {
        if (player == null)
            return;

        bool left =
            player.IsFacingLeft();

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                left
                    ? -Mathf.Abs(attackDistance)
                    : Mathf.Abs(attackDistance),
                0f
            ) +
            attackOffset;

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireCube(
            center,
            attackSize
        );
    }
}