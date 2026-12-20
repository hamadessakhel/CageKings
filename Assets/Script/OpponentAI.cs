using UnityEngine;
using System.Collections;

public class OpponentAI : MonoBehaviour
{
    public Transform player;

    public float moveSpeed = 1.5f;
    public float rotationSpeed = 10f;
    public float attackRange = 1.3f;
    public float attackCooldown = 1.5f;

    public float punchDamage = 8f;
    public float kickDamage = 15f;

    public float punchStaminaCost = 12f;
    public float kickStaminaCost = 22f;

    public bool isBlocking;
    public bool isAttacking;

    private Rigidbody rb;
    private Animator animator;
    private FighterHealth ownHealth;
    private FighterHealth playerHealth;
    private FighterStamina stamina;

    private float nextAttackTime;
    private string currentAnimation = "";

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        ownHealth = GetComponent<FighterHealth>();
        stamina = GetComponent<FighterStamina>();

        if (stamina == null)
        {
            Debug.LogWarning(
                "Opponent is missing FighterStamina."
            );
        }
    }

    void Start()
    {
        if (player != null)
        {
            playerHealth =
                player.GetComponent<FighterHealth>();
        }
    }

    void FixedUpdate()
    {
        if (player == null || playerHealth == null)
            return;

        if (ownHealth.isKnockedOut ||
            playerHealth.isKnockedOut)
        {
            StopMovement();

            if (!ownHealth.isKnockedOut)
                PlayAnimation("Idle");

            return;
        }

        Vector3 direction =
            player.position - rb.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }

        if (isAttacking || isBlocking)
        {
            StopMovement();
            return;
        }

        if (distance > attackRange)
        {
            Vector3 velocity =
                direction.normalized * moveSpeed;

            velocity.y = rb.linearVelocity.y;

            rb.linearVelocity = velocity;

            PlayAnimation("WalkForward");
        }
        else
        {
            StopMovement();

            PlayAnimation("Idle");

            if (Time.time >= nextAttackTime)
            {
                ChooseAction();
            }
        }
    }

    void ChooseAction()
    {
        int action = Random.Range(0, 100);

        if (action < 50)
        {
            if (TryAttack(
                "Punch",
                punchDamage,
                0.8f,
                1.5f,
                punchStaminaCost))
            {
                return;
            }
        }
        else if (action < 80)
        {
            if (TryAttack(
                "Kick",
                kickDamage,
                1.2f,
                2f,
                kickStaminaCost))
            {
                return;
            }

            if (TryAttack(
                "Punch",
                punchDamage,
                0.8f,
                1.5f,
                punchStaminaCost))
            {
                return;
            }
        }

        StartCoroutine(Block());
    }

    bool TryAttack(
        string animationName,
        float damage,
        float duration,
        float range,
        float staminaCost)
    {
        if (stamina == null)
            return false;

        if (!stamina.TrySpend(staminaCost))
            return false;

        StartCoroutine(Attack(
            animationName,
            damage,
            duration,
            range
        ));

        return true;
    }

    IEnumerator Attack(
        string animationName,
        float damage,
        float duration,
        float range)
    {
        isAttacking = true;

        StopMovement();

        PlayAnimation(animationName);

        yield return new WaitForSeconds(duration * 0.4f);

        if (!ownHealth.isKnockedOut &&
            !playerHealth.isKnockedOut)
        {
            float distance = Vector3.Distance(
                transform.position,
                player.position
            );

            if (distance <= range)
            {
                StrikeHitbox.Open(
                    transform,
                    playerHealth,
                    damage,
                    range,
                    animationName == "Kick"
                );
            }
        }

        yield return new WaitForSeconds(duration * 0.6f);

        isAttacking = false;

        if (!ownHealth.isKnockedOut)
        {
            PlayAnimation("Idle");
        }

        nextAttackTime = Time.time + attackCooldown;
    }

    IEnumerator Block()
    {
        isBlocking = true;

        StopMovement();

        PlayAnimation("Block");

        yield return new WaitForSeconds(1f);

        isBlocking = false;

        if (!ownHealth.isKnockedOut)
        {
            PlayAnimation("Idle");
        }

        nextAttackTime = Time.time + attackCooldown;
    }

    void StopMovement()
    {
        rb.linearVelocity = new Vector3(
            0f,
            rb.linearVelocity.y,
            0f
        );
    }

    void PlayAnimation(string animationName)
    {
        if (currentAnimation == animationName)
            return;

        animator.CrossFade(animationName, 0.1f);

        currentAnimation = animationName;
    }

    public void Interrupt()
    {
        StopAllCoroutines();

        isAttacking = false;
        isBlocking = false;

        StopMovement();

        currentAnimation = "";

        nextAttackTime = Time.time + attackCooldown;
    }
}