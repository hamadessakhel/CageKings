using UnityEngine;

[DefaultExecutionOrder(100)]
public class AttackFacingLock : MonoBehaviour
{
    public Transform opponent;

    private Rigidbody rb;
    private PlayerCombat combat;
    private FighterHealth health;

    private bool wasAttacking;

    private Quaternion lockedRotation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        combat =
            GetComponent<PlayerCombat>();

        health =
            GetComponent<FighterHealth>();
    }

    void Update()
    {
        if (opponent == null ||
            rb == null ||
            combat == null ||
            Time.timeScale == 0f)
            return;

        if (health != null &&
            health.isKnockedOut)
            return;

        if (combat.isAttacking &&
            !wasAttacking)
        {
            lockedRotation = GetFacingRotation();

            rb.rotation = lockedRotation;
        }

        wasAttacking = combat.isAttacking;
    }

    void FixedUpdate()
    {
        if (opponent == null ||
            rb == null ||
            combat == null)
            return;

        if (health != null &&
            health.isKnockedOut)
            return;

        if (combat.isAttacking)
        {
            rb.MoveRotation(lockedRotation);
        }
        else if (combat.isBlocking)
        {
            rb.MoveRotation(
                GetFacingRotation()
            );
        }
    }

    Quaternion GetFacingRotation()
    {
        Vector3 direction =
            opponent.position - rb.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return rb.rotation;

        return Quaternion.LookRotation(direction);
    }
}