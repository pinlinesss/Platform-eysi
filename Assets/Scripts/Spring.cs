using UnityEngine;

public class Spring : MonoBehaviour
{
    [SerializeField] private float springForce = 19f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Throw the player up, keeping the sideways speed.
        Rigidbody2D rb = other.attachedRigidbody;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, springForce);
    }
}
