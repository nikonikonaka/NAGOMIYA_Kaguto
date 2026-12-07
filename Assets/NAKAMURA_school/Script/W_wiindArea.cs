using UnityEngine;

public class Boost : MonoBehaviour
{
    [SerializeField] private float power = 20f;
    [SerializeField] private ParticleSystem windEffect;

    private Rigidbody2D playerRb;

    private void Start()
    {
        playerRb = GetComponentInParent<Rigidbody2D>();

        if (windEffect != null)
            windEffect.Play();
    }

    private void FixedUpdate()
    {
        if (playerRb != null)
        {
            playerRb.AddForce(Vector2.up * power);
        }
    }

    private void OnDestroy()
    {
        if (windEffect != null)
            windEffect.Stop();
    }
}