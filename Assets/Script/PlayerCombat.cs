using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    public float punchDuration = 0.8f;
    public float kickDuration = 1.2f;

    public float punchDamage = 10f;
    public float kickDamage = 20f;

    public float punchRange = 1.5f;
    public float kickRange = 2f;

    public float punchStaminaCost = 12f;
    public float kickStaminaCost = 22f;

    public FighterHealth opponentHealth;

    public bool isAttacking;
    public bool isBlocking;

    private Animator animator;
    private PlayerMovement movement;
    private Rigidbody rb;
    private FighterHealth health;
    private FighterStamina stamina;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        movement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody>();
        health = GetComponent<FighterHealth>();
        stamina = GetComponent<FighterStamina>();

        if (stamina == null)
        {
            Debug.LogWarning(
                "Player is missing FighterStamina."
            );
        }
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null ||
            isAttacking ||
            health.isKnockedOut)
            return;

        if (opponentHealth != null &&
            opponentHealth.isKnockedOut)
            return;

        if (keyboard.lKey.isPressed)
        {
            if (!isBlocking)
            {
                isBlocking = true;
                movement.enabled = false;

                StopMovement();

                animator.CrossFade("Block", 0.1f);
            }

            return;
        }

        if (isBlocking)
        {
            isBlocking = false;

            animator.CrossFade("Idle", 0.1f);

            movement.enabled = true;
        }

        if (keyboard.jKey.wasPressedThisFrame)
        {
            if (stamina != null &&
                stamina.TrySpend(punchStaminaCost))
            {
                StartCoroutine(Attack(
                    "Punch",
                    punchDuration,
                    punchDamage,
                    punchRange
                ));
            }
            else
            {
                Debug.Log("Not enough stamina to punch!");
            }
        }
        else if (keyboard.kKey.wasPressedThisFrame)
        {
            if (stamina != null &&
                stamina.TrySpend(kickStaminaCost))
            {
                StartCoroutine(Attack(
                    "Kick",
                    kickDuration,
                    kickDamage,
                    kickRange
                ));
            }
            else
            {
                Debug.Log("Not enough stamina to kick!");
            }
        }
    }

    IEnumerator Attack(
        string animationName,
        float duration,
        float damage,
        float range)
    {
        isAttacking = true;

        movement.enabled = false;

        StopMovement();

        animator.CrossFade(animationName, 0.05f);

        yield return new WaitForSeconds(duration * 0.4f);

        if (!health.isKnockedOut)
        {
            DealDamage(
                damage,
                range,
                animationName == "Kick"
            );
        }

        yield return new WaitForSeconds(duration * 0.6f);

        if (!health.isKnockedOut)
        {
            animator.CrossFade("Idle", 0.1f);

            isAttacking = false;
            movement.enabled = true;
        }
    }

    void DealDamage(
        float damage,
        float range,
        bool isKick)
    {
        if (opponentHealth == null ||
            opponentHealth.isKnockedOut)
            return;

        Vector3 direction =
            opponentHealth.transform.position -
            transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= range &&
            Vector3.Dot(
                transform.forward,
                direction.normalized
            ) > 0.3f)
        {
            StrikeHitbox.Open(
                transform,
                opponentHealth,
                damage,
                range,
                isKick
            );
        }
        else
        {
            Debug.Log("Attack missed!");
        }
    }

    void StopMovement()
    {
        rb.linearVelocity = new Vector3(
            0f,
            rb.linearVelocity.y,
            0f
        );
    }
}