using UnityEngine;

public class ProfessionalFightCamera : MonoBehaviour
{
    public Transform player;
    public Transform opponent;

    public float height = 2.3f;
    public float minDistance = 3.4f;
    public float maxDistance = 5.2f;
    public float smoothSpeed = 6f;
    public float lookHeight = 0.95f;
    public float arenaRadius = 4.3f;

    private Vector3 cameraSide;
    private bool initialized;

    void LateUpdate()
    {
        if (player == null || opponent == null)
            return;

        Vector3 center =
            (player.position + opponent.position) / 2f;

        Vector3 direction =
            opponent.position - player.position;

        direction.y = 0f;

        float separation = direction.magnitude;

        if (separation > 0.1f)
        {
            Vector3 newSide = Vector3.Cross(
                Vector3.up,
                direction.normalized
            );

            if (!initialized)
            {
                Vector3 currentSide =
                    transform.position - center;

                currentSide.y = 0f;

                if (Vector3.Dot(
                    newSide, currentSide) < 0f)
                {
                    newSide = -newSide;
                }

                cameraSide = newSide;
            }
            else
            {
                if (Vector3.Dot(
                    newSide, cameraSide) < 0f)
                {
                    newSide = -newSide;
                }

                cameraSide = Vector3.Slerp(
                    cameraSide,
                    newSide,
                    Time.deltaTime * smoothSpeed
                ).normalized;
            }
        }

        if (cameraSide.sqrMagnitude < 0.01f)
            cameraSide = Vector3.back;

        float distance = Mathf.Clamp(
            minDistance + separation * 0.4f,
            minDistance,
            maxDistance
        );

        Vector3 desiredPosition =
            center +
            cameraSide * distance +
            Vector3.up * height;

        desiredPosition =
            ClampInsideArena(desiredPosition);

        Vector3 flatOffset =
            desiredPosition - center;

        flatOffset.y = 0f;

        if (flatOffset.magnitude < 1.5f)
        {
            Vector3 alternative =
                ClampInsideArena(
                    center -
                    cameraSide * distance +
                    Vector3.up * height
                );

            Vector3 alternativeOffset =
                alternative - center;

            alternativeOffset.y = 0f;

            if (alternativeOffset.magnitude >
                flatOffset.magnitude + 0.5f)
            {
                cameraSide = -cameraSide;
                desiredPosition = alternative;
            }
        }

        if (!initialized)
        {
            transform.position = desiredPosition;
            initialized = true;
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                Time.deltaTime * smoothSpeed
            );
        }

        Vector3 lookTarget =
            center + Vector3.up * lookHeight;

        Quaternion targetRotation =
            Quaternion.LookRotation(
                lookTarget - transform.position
            );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * smoothSpeed
        );
    }

    Vector3 ClampInsideArena(Vector3 position)
    {
        Vector2 horizontal = new Vector2(
            position.x,
            position.z
        );

        horizontal = Vector2.ClampMagnitude(
            horizontal,
            arenaRadius
        );

        position.x = horizontal.x;
        position.z = horizontal.y;

        return position;
    }
}