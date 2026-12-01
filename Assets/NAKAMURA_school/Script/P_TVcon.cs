using UnityEngine;
using UnityEngine.InputSystem;

public class TVCon : MonoBehaviour
{
    public Player1_con player;

    [Header("コピー画像")]
    public SpriteRenderer mySprite;

    private CopyType currentCopy =
        CopyType.None;

    private Sprite copiedSprite;

    public enum CopyType
    {
        None,
        Water,
        Spring
    }

    void Update()
    {
        if (player == null)
            return;

        if (player.myPad == null)
            return;

        UpdateFlip();

        // Xでコピー
        if (player.myPad.buttonNorth.wasPressedThisFrame)
        {
            CopyNearestEnemy();
        }

        // Bでコピー技
        if (player.myPad.buttonEast.wasPressedThisFrame)
        {
            UseCopiedSkill();
        }
    }

    void CopyNearestEnemy()
    {
        Player_Health[] players =
            FindObjectsOfType<Player_Health>();

        float bestDistance =
            float.MaxValue;

        GameObject target = null;

        foreach (Player_Health hp in players)
        {
            if (hp.gameObject == gameObject)
                continue;

            float dist =
                Vector2.Distance(
                    transform.position,
                    hp.transform.position
                );

            if (dist < bestDistance)
            {
                bestDistance = dist;
                target = hp.gameObject;
            }
        }

        if (target == null)
            return;

        CopyCharacter(target);
    }

    void CopyCharacter(
        GameObject target)
    {
        SpriteRenderer targetSR =
            target.GetComponent<SpriteRenderer>();

        if (targetSR != null &&
           mySprite != null)
        {
            copiedSprite =
                targetSR.sprite;

            mySprite.sprite =
                copiedSprite;
        }

        if (target.GetComponent<P_WaterServer>())
        {
            currentCopy =
                CopyType.Water;

            Debug.Log("Waterコピー");
        }
        else if (target.GetComponent<P_Springcon>())
        {
            currentCopy =
                CopyType.Spring;

            Debug.Log("Springコピー");
        }
        else
        {
            currentCopy =
                CopyType.None;

            Debug.Log("コピー失敗");
        }
    }

    void UseCopiedSkill()
    {
        switch (currentCopy)
        {
            case CopyType.Water:
                WaterAttack();
                break;

            case CopyType.Spring:
                SpringAttack();
                break;
        }
    }

    void WaterAttack()
    {
        Debug.Log("コピー水攻撃");
    }

    void SpringAttack()
    {
        Debug.Log("コピースプリング");
    }

    void UpdateFlip()
    {
        if (mySprite == null)
            return;

        mySprite.flipX =
            player.IsFacingLeft();
    }
}