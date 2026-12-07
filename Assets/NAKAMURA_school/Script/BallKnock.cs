
using UnityEngine;
using System.Collections.Generic;

public class P_BallKnockback : MonoBehaviour
{
    [Header("吹っ飛ばし設定")]
    public float knockbackForce = 100f;

    [Header("上方向補正")]
    public float knockbackY = 30f;

    [Header("反射後の速度")]
    public float minSpeed = 40f;

    private HashSet<Rigidbody2D> hitTargets =
        new HashSet<Rigidbody2D>();

    private int tamaLayer;

    void Awake()
    {
        tamaLayer = LayerMask.NameToLayer("tama");
    }

    // Collision OFF用
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckTarget(collision.gameObject);
    }

    // Trigger ON用
    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckTarget(other.gameObject);
    }

    void CheckTarget(GameObject target)
    {
        // tamaレイヤー以外無視
        if (target.layer != tamaLayer)
            return;

        Rigidbody2D targetRb =
            target.GetComponent<Rigidbody2D>();

        if (targetRb == null)
            targetRb = target.GetComponentInParent<Rigidbody2D>();

        if (targetRb == null)
            return;

        // 同じ玉への連続発動防止
        if (hitTargets.Contains(targetRb))
            return;

        hitTargets.Add(targetRb);

        // 自分から相手を遠ざける方向
        // 自分から相手を遠ざける方向
        Vector2 direction =
            (targetRb.worldCenterOfMass -
            (Vector2)transform.position).normalized;

        if (direction == Vector2.zero)
            direction = Vector2.right;

        // 強制的に吹っ飛ばす
        targetRb.linearVelocity = Vector2.zero;

        targetRb.AddForce(
            direction * knockbackForce +
            Vector2.up * knockbackY,
            ForceMode2D.Impulse
        );

        // 最低速度を保証
        if (targetRb.linearVelocity.magnitude < minSpeed)
        {
            targetRb.linearVelocity =
                targetRb.linearVelocity.normalized * minSpeed;
        }

        Debug.Log("矢を強烈に吹っ飛ばした！");
    }
}
