using UnityEngine;
using UnityEngine.InputSystem;

public class P_TVCon : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player1_con player;

    [Header("弾Prefab")]
    public GameObject[] bulletPrefabs;

    [Header("オーラPrefab")]
    public GameObject[] auraPrefabs;

    [Header("発射位置")]
    public Transform shotPoint;

    [Header("オーラ表示位置")]
    public Transform auraPoint;

    private int currentIndex = 0;

    private GameObject currentAura;

    void Start()
    {
        UpdateAura();
    }

    void Update()
    {
        if (player == null)
            return;

        if (player.myPad == null)
            return;

        // Bで弾切替
        if (player.myPad.buttonEast.wasPressedThisFrame)
        {
            NextBullet();
        }

        // Xで発射
        if (player.myPad.buttonNorth.wasPressedThisFrame)
        {
            Shoot();
        }

        UpdateAuraDirection();
    }

    void NextBullet()
    {
        if (bulletPrefabs == null)
            return;

        if (bulletPrefabs.Length == 0)
            return;

        currentIndex++;

        if (currentIndex >= bulletPrefabs.Length)
        {
            currentIndex = 0;
        }

        UpdateAura();

        Debug.Log(
            "現在の弾 : " +
            bulletPrefabs[currentIndex].name
        );
    }

    void UpdateAura()
    {
        if (auraPrefabs == null)
            return;

        if (auraPrefabs.Length == 0)
            return;

        if (currentIndex >= auraPrefabs.Length)
            return;

        if (currentAura != null)
        {
            Destroy(currentAura);
        }

        if (auraPoint == null)
            return;

        currentAura =
            Instantiate(
                auraPrefabs[currentIndex],
                auraPoint
            );

        currentAura.transform.localPosition =
            Vector3.zero;

        currentAura.transform.localRotation =
            Quaternion.identity;
    }

    void UpdateAuraDirection()
    {
        if (currentAura == null)
            return;

        Vector3 scale =
            currentAura.transform.localScale;

        scale.x =
            player.IsFacingLeft()
            ? -Mathf.Abs(scale.x)
            : Mathf.Abs(scale.x);

        currentAura.transform.localScale =
            scale;
    }

    void Shoot()
    {
        if (bulletPrefabs == null)
            return;

        if (bulletPrefabs.Length == 0)
            return;

        Vector3 spawnPos;

        if (shotPoint != null)
        {
            spawnPos = shotPoint.position;
        }
        else
        {
            float dir =
                player.IsFacingLeft()
                ? -1f
                : 1f;

            spawnPos =
                transform.position +
                new Vector3(
                    dir * 1.5f,
                    0f,
                    0f
                );
        }

        GameObject bullet =
            Instantiate(
                bulletPrefabs[currentIndex],
                spawnPos,
                Quaternion.identity
            );

        if (player.IsFacingLeft())
        {
            Vector3 scale =
                bullet.transform.localScale;

            scale.x =
                -Mathf.Abs(scale.x);

            bullet.transform.localScale =
                scale;
        }
    }
}