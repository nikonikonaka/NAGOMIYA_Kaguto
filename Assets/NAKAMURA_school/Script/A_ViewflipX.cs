using UnityEngine;

public class ChildViewFlip : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player1_con player1;
    public Player2_con player2;

    [Header("鏡映変換の中心")]
    public GameObject centerObject;

    [Header("位置の鏡映変換")]
    public bool flipPosition = true;

    [Header("鏡映する軸")]
    public bool flipX = true;
    public bool flipY = false;

    [Header("Scaleの反転")]
    public bool flipScale = false;

    private Vector3 defaultLocalPos;
    private Vector3 defaultScale;

    private Transform originalParent;

    // 鏡映中心の初期ローカル座標
    private Vector3 centerLocalPos;

    void Awake()
    {
        defaultLocalPos = transform.localPosition;
        defaultScale = transform.localScale;

        originalParent = transform.parent;

        if (centerObject != null)
        {
            // centerObjectを自分の親の座標系に変換
            if (originalParent != null)
            {
                centerLocalPos =
                    originalParent.InverseTransformPoint(
                        centerObject.transform.position
                    );
            }
            else
            {
                centerLocalPos =
                    centerObject.transform.position;
            }
        }
    }

    void LateUpdate()
    {
        bool left;

        if (player1 != null)
        {
            left = player1.IsFacingLeft();
        }
        else if (player2 != null)
        {
            left = player2.IsFacingLeft();
        }
        else
        {
            return;
        }

        Vector3 pos = defaultLocalPos;

        if (flipPosition && centerObject != null && left)
        {
            // 中心からの相対位置
            Vector3 offset =
                defaultLocalPos - centerLocalPos;

            // X方向の鏡映
            if (flipX)
            {
                offset.x = -offset.x;
            }

            // Y方向の鏡映
            if (flipY)
            {
                offset.y = -offset.y;
            }

            // 中心を基準に鏡映
            pos = centerLocalPos + offset;
        }

        // ローカル座標なのでプレイヤーと一緒に移動
        transform.localPosition = pos;

        // Scaleは位置とは独立
        Vector3 scale = defaultScale;

        if (flipScale && left)
        {
            if (flipX)
            {
                scale.x = -defaultScale.x;
            }

            if (flipY)
            {
                scale.y = -defaultScale.y;
            }
        }

        transform.localScale = scale;
    }
}
/*using UnityEngine;

public class ChildViewFlip : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player1_con player1;
    public Player2_con player2;

    [Header("反転の中心")]
    public GameObject centerObject;

    [Header("左右反転設定")]
    public bool flipPosition = true;
    public bool flipScale = false;

    [Header("位置調整")]
    public Vector3 rightPosition = Vector3.zero;
    public Vector3 leftPosition = Vector3.zero;

    private Vector3 defaultLocalPos;
    private Vector3 defaultScale;

    void Awake()
    {
        defaultLocalPos = transform.localPosition;
        defaultScale = transform.localScale;
    }

    void LateUpdate()
    {
        bool left;

        if (player1 != null)
        {
            left = player1.IsFacingLeft();
        }
        else if (player2 != null)
        {
            left = player2.IsFacingLeft();
        }
        else
        {
            return;
        }

        // 初期位置は絶対に反転させない
        Vector3 pos = defaultLocalPos;

        if (flipPosition && centerObject != null)
        {
            // Inspectorの補正値だけ左右反転
            Vector3 offset = left ? leftPosition : rightPosition;

            if (left)
            {
                offset.x = -offset.x;
            }

            pos += offset;
        }

        transform.localPosition = pos;

        // Scaleの反転は完全に独立
        Vector3 scale = defaultScale;

        if (flipScale && left)
        {
            scale.x = -defaultScale.x;
        }

        transform.localScale = scale;
    }
}*/