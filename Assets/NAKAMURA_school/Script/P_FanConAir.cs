using UnityEngine;

public class P_FanConAir : MonoBehaviour
{
    [Header("画像")]
    public GameObject defaultImage;
    public GameObject plugImage;

    [Header("プレイヤー")]
    public Player1_con player;

    [Header("接地判定")]
    public GroundCheck groundCheck;

    [Header("伸びる長さ")]
    public float airLength = 4f;

    private Vector3 plugDefaultScale;

    void Start()
    {
        if (plugImage != null)
        {
            plugDefaultScale =
                plugImage.transform.localScale;
        }

        ShowImage(defaultImage);
    }

    void Update()
    {
        if (groundCheck == null)
            return;

        UpdateDirection();

        // 空中
        if (!groundCheck.isGround)
        {
            ShowImage(plugImage);

            plugImage.transform.localScale =
                new Vector3(
                    plugDefaultScale.x,
                    airLength,
                    plugDefaultScale.z
                );
        }
        // 地上
        else
        {
            plugImage.transform.localScale =
                plugDefaultScale;

            ShowImage(defaultImage);
        }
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
}