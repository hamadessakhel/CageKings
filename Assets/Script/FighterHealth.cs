using UnityEngine;
using System.Collections;

public class FighterHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public bool isKnockedOut;

    private Animator animator;
    private PlayerMovement movement;
    private PlayerCombat combat;
    private OpponentAI ai;
    private Rigidbody rb;

    void Awake()
    {
        currentHealth = maxHealth;

        animator = GetComponentInChildren<Animator>();
        movement = GetComponent<PlayerMovement>();
        combat = GetComponent<PlayerCombat>();
        ai = GetComponent<OpponentAI>();
        rb = GetComponent<Rigidbody>();
    }

    public void TakeDamage(float damage)
    {
        if (isKnockedOut)
            return;

        bool blocking =
            (combat != null && combat.isBlocking) ||
            (ai != null && ai.isBlocking);

        if (blocking)
            damage *= 0.25f;

        currentHealth = Mathf.Max(
            0f, currentHealth - damage
        );

        Debug.Log(gameObject.name +
            " Health: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Knockout();
        }
        else if (ai != null && !blocking)
        {
            StopAllCoroutines();
            StartCoroutine(HitReaction());
        }
    }

    IEnumerator HitReaction()
    {
        ai.Interrupt();
        ai.enabled = false;

        animator.CrossFade("HitReaction", 0.05f);

        yield return new WaitForSeconds(0.5f);

        if (!isKnockedOut)
        {
            animator.CrossFade("Idle", 0.1f);
            ai.enabled = true;
        }
    }

    void Knockout()
    {
        isKnockedOut = true;

        StopAllCoroutines();

        if (ai != null)
        {
            ai.Interrupt();
            ai.enabled = false;
        }

        if (combat != null)
        {
            combat.StopAllCoroutines();
            combat.enabled = false;
        }

        if (movement != null)
            movement.enabled = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        animator.CrossFade("Knockout", 0.1f);

        Debug.Log(gameObject.name +
            " has been knocked out!");
    }
}