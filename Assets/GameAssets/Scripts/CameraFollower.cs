using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [Header("Player Character (Capsule)")]
    public Transform player; // Assign your Capsule here in the Inspector

    [Header("Offset Settings")]
    public Vector3 offset = new Vector3(0, 5, -10);

    [Header("Follow Settings")]
    public float followSmoothness = 0.1f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (player == null) return;

        // Target position relative to capsule
        Vector3 desiredPosition = player.position + offset;

        // Smoothly move camera
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            followSmoothness
        );

        // Look at capsule instead of matching forward
        transform.LookAt(player);
    }
}
