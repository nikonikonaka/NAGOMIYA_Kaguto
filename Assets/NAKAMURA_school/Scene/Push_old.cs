using UnityEngine;

public class Push_old : MonoBehaviour
{
    [SerializeField]
    private float pushDistance = 1.0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Vector2 dir =
            (other.transform.position - transform.position).normalized;

        other.transform.position =
            (Vector2)other.transform.position +
            dir * pushDistance;
    }
}