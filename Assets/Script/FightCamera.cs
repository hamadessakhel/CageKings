using UnityEngine;

public class FightCamera : MonoBehaviour
{
    public Transform player;
    public Transform opponent;

    public float height = 5f;
    public float minDistance = 6f;
    public float maxDistance = 10f;
    public float smoothSpeed = 5f;
    public float lookHeight = 1f;

    void LateUpdate()
    {
        if (player == null || opponent == null)
            return;

        Vector3 center =
            (player.position + opponent.position) / 2f;

        float separation = Vector3.Distance(
            player.position,
            opponent.position
        );

        float distance = Mathf.Clamp(
            minDistance + separation * 0.5f,
            minDistance,
            maxDistance
        );

        Vector3 desiredPosition = center +
            new Vector3(0f, height, -distance);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            Time.deltaTime * smoothSpeed
        );

        Vector3 lookTarget =
            center + Vector3.up * lookHeight;

        Quaternion desiredRotation =
            Quaternion.LookRotation(
                lookTarget - transform.position
            );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            Time.deltaTime * smoothSpeed
        );
    }
}