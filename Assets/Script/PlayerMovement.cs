using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 10f;

    public Transform opponent;

    private Rigidbody rb;
    private Animator animator;
    private FighterHealth health;

    private string currentAnimation = "";

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        animator =
            GetComponentInChildren<Animator>();

        health =
            GetComponent<FighterHealth>();
    }

    void OnEnable()
    {
        currentAnimation = "";
    }

    void FixedUpdate()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null ||
            opponent == null ||
            rb == null)
        {
            StopMovement();
            return;
        }

        if (health != null &&
            health.isKnockedOut)
        {
            StopMovement();
            return;
        }

        Vector3 forward =
            opponent.position - rb.position;

        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
        {
            StopMovement();
            return;
        }

        forward.Normalize();

        Vector3 right = Vector3.Cross(
            Vector3.up,
            forward
        );

        Quaternion targetRotation =
            Quaternion.LookRotation(forward);

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                1f - Mathf.Exp(
                    -rotationSpeed *
                    Time.fixedDeltaTime
                )
            )
        );

        float vertical = 0f;
        float horizontal = 0f;

        if (keyboard.wKey.isPressed)
            vertical += 1f;

        if (keyboard.sKey.isPressed)
            vertical -= 1f;

        if (keyboard.dKey.isPressed)
            horizontal += 1f;

        if (keyboard.aKey.isPressed)
            horizontal -= 1f;

        Vector3 direction =
            forward * vertical +
            right * horizontal;

        direction = Vector3.ClampMagnitude(
            direction, 1f
        );

        Vector3 velocity =
            direction * moveSpeed;

        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;

        if (direction.sqrMagnitude > 0.01f)
        {
            if (vertical < 0f)
                PlayAnimation("WalkBackward");
            else
                PlayAnimation("WalkForward");
        }
        else
        {
            PlayAnimation("Idle");
        }
    }

    void PlayAnimation(string animationName)
    {
        if (animator == null ||
            currentAnimation == animationName)
            return;

        animator.CrossFade(
            animationName, 0.12f
        );

        currentAnimation = animationName;
    }

    void StopMovement()
    {
        if (rb == null)
            return;

        rb.linearVelocity = new Vector3(
            0f,
            rb.linearVelocity.y,
            0f
        );
    }

    void OnDisable()
    {
        StopMovement();
    }
}