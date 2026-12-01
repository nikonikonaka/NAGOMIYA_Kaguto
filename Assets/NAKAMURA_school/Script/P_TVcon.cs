using UnityEngine;
using UnityEngine.InputSystem;

public class P_TVCon : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player1_con player;

    [Header("テレビ本体")]
    public SpriteRenderer mySprite;

    [Header("画面中心")]
    public Transform screenPoint;

    [Header("表示キャラ")]
    public GameObject[] characterPrefabs;

    [Header("TV画面サイズ")]
    public float targetDisplaySize = 1.2f;

    [Header("攻撃範囲")]
    public Vector2 attackSize =
        new Vector2(3f, 2f);

    public float attackDistance = 2f;

    [Header("ダメージ")]
    public int waterDamage = 40;
    public int springDamage = 35;
    public int gunDamage = 30;
    public int swordDamage = 50;

    [Header("吹っ飛ばし")]
    public float waterForce = 20f;
    public float springForce = 35f;
    public float gunForce = 25f;
    public float swordForce = 45f;

    private int currentIndex = 0;

    private GameObject currentCharacter;

    public enum TVMode
    {
        Water,
        Spring,
        Gun,
        Sword
    }

    private TVMode currentMode =
        TVMode.Water;

    void Start()
    {
        SpawnCharacter();
    }

    void Update()
    {
        if (player == null)
            return;

        if (player.myPad == null)
            return;

        UpdateFlip();

        // Bでキャラ切替
        if (player.myPad.buttonEast.wasPressedThisFrame)
        {
            NextCharacter();
        }

        // Xで攻撃
        if (player.myPad.buttonNorth.wasPressedThisFrame)
        {
            UseSkill();
        }
    }

    void NextCharacter()
    {
        if (characterPrefabs == null)
            return;

        if (characterPrefabs.Length == 0)
            return;

        currentIndex++;

        if (currentIndex >= characterPrefabs.Length)
        {
            currentIndex = 0;
        }

        currentMode =
            (TVMode)Mathf.Clamp(
                currentIndex,
                0,
                3
            );

        SpawnCharacter();

        Debug.Log(
            "切替 : " +
            currentMode
        );
    }

    void SpawnCharacter()
    {
        if (screenPoint == null)
            return;

        if (characterPrefabs == null)
            return;

        if (characterPrefabs.Length == 0)
            return;

        if (currentCharacter != null)
        {
            Destroy(currentCharacter);
        }

        currentCharacter =
            Instantiate(
                characterPrefabs[currentIndex],
                screenPoint
            );

        currentCharacter.transform.localPosition =
            Vector3.zero;

        currentCharacter.transform.localRotation =
            Quaternion.identity;

        // 全スクリプト停止
        foreach (
            MonoBehaviour mono in
            currentCharacter.GetComponentsInChildren<MonoBehaviour>(true)
        )
        {
            mono.enabled = false;
        }

        // 当たり判定停止
        foreach (
            Collider2D col in
            currentCharacter.GetComponentsInChildren<Collider2D>(true)
        )
        {
            col.enabled = false;
        }

        // Rigidbody停止
        foreach (
            Rigidbody2D rb in
            currentCharacter.GetComponentsInChildren<Rigidbody2D>(true)
        )
        {
            rb.simulated = false;
        }

        FitCharacterToTV();
    }

    void FitCharacterToTV()
    {
        if (currentCharacter == null)
            return;

        SpriteRenderer sr =
            currentCharacter.GetComponentInChildren<SpriteRenderer>();

        if (sr == null)
            return;

        Bounds b = sr.bounds;

        float maxSize =
            Mathf.Max(
                b.size.x,
                b.size.y
            );

        if (maxSize <= 0.01f)
            return;

        float scale =
            targetDisplaySize / maxSize;

        currentCharacter.transform.localScale =
            Vector3.one * scale;
    }

    void UseSkill()
    {
        switch (currentMode)
        {
            case TVMode.Water:
                WaterAttack();
                break;

            case TVMode.Spring:
                SpringAttack();
                break;

            case TVMode.Gun:
                GunAttack();
                break;

            case TVMode.Sword:
                SwordAttack();
                break;
        }
    }

    void WaterAttack()
    {
        Debug.Log("TV Water");

        DamageEnemy(
            waterDamage,
            waterForce,
            5f
        );
    }

    void SpringAttack()
    {
        Debug.Log("TV Spring");

        DamageEnemy(
            springDamage,
            springForce,
            12f
        );
    }

    void GunAttack()
    {
        Debug.Log("TV Gun");

        DamageEnemy(
            gunDamage,
            gunForce,
            2f
        );
    }

    void SwordAttack()
    {
        Debug.Log("TV Sword");

        DamageEnemy(
            swordDamage,
            swordForce,
            8f
        );
    }

    void DamageEnemy(
        int damage,
        float force,
        float upForce
    )
    {
        float dir =
            player.IsFacingLeft()
            ? -1f
            : 1f;

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                attackDistance * dir,
                0f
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

            if (
                hp.gameObject ==
                transform.gameObject
            )
            {
                continue;
            }

            hp.TakeDamage(damage);

            Rigidbody2D rb =
                hp.GetComponentInParent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity =
                    new Vector2(
                        dir * force,
                        upForce
                    );
            }
        }
    }

    void UpdateFlip()
    {
        bool left =
            player.IsFacingLeft();

        if (mySprite != null)
        {
            mySprite.flipX = left;
        }

        if (currentCharacter != null)
        {
            Vector3 scale =
                currentCharacter.transform.localScale;

            scale.x =
                left
                ? -Mathf.Abs(scale.x)
                : Mathf.Abs(scale.x);

            currentCharacter.transform.localScale =
                scale;
        }
    }

    void OnDrawGizmosSelected()
    {
        float dir = 1f;

        if (player != null)
        {
            dir =
                player.IsFacingLeft()
                ? -1f
                : 1f;
        }

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                attackDistance * dir,
                0f
            );

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireCube(
            center,
            attackSize
        );
    }
}