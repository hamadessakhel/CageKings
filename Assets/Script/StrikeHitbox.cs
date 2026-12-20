using UnityEngine;

public class StrikeHitbox : MonoBehaviour
{
    private FighterHealth target;
    private FighterHealth owner;
    private BoxCollider hitbox;

    private float damage;
    private float endTime;
    private bool active;
    private bool kickAttack;

    public static void Open(
        Transform attacker,
        FighterHealth opponent,
        float damage,
        float range,
        bool isKick)
    {
        string boxName = isKick ?
            "KickHitbox" : "PunchHitbox";

        Transform existing = attacker.Find(boxName);

        StrikeHitbox strike;

        if (existing == null)
        {
            GameObject obj = new GameObject(boxName);

            obj.transform.SetParent(attacker, false);

            BoxCollider box = obj.AddComponent<BoxCollider>();
            box.isTrigger = true;

            strike = obj.AddComponent<StrikeHitbox>();
            strike.hitbox = box;
        }
        else
        {
            strike = existing.GetComponent<StrikeHitbox>();
        }

        strike.owner = attacker.GetComponent<FighterHealth>();
        strike.target = opponent;
        strike.damage = damage;
        strike.kickAttack = isKick;

        float length = range - 0.2f;

        strike.transform.localPosition = new Vector3(
            0f,
            isKick ? 0.8f : 1.2f,
            length / 2f
        );

        strike.hitbox.size = new Vector3(
            isKick ? 1f : 0.8f,
            isKick ? 0.9f : 0.6f,
            length
        );

        strike.active = true;
        strike.endTime = Time.time + 0.15f;

        strike.hitbox.enabled = true;

        strike.CheckContact();
    }

    void FixedUpdate()
    {
        if (!active)
            return;

        if (Time.time >= endTime ||
            owner == null ||
            owner.isKnockedOut)
        {
            CloseHitbox();
            return;
        }

        CheckContact();
    }

    void CheckContact()
    {
        Collider[] contacts = Physics.OverlapBox(
            transform.position,
            Vector3.Scale(
                hitbox.size / 2f,
                transform.lossyScale
            ),
            transform.rotation,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider contact in contacts)
        {
            TryHit(contact);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        TryHit(other);
    }

    void OnTriggerStay(Collider other)
    {
        TryHit(other);
    }

    void TryHit(Collider other)
    {
        if (!active || other.isTrigger || target == null)
            return;

        FighterHealth hit =
            other.GetComponentInParent<FighterHealth>();

        if (hit == target && !target.isKnockedOut)
        {
            CloseHitbox();

            target.TakeDamage(damage);

            PlayImpact(other.ClosestPoint(transform.position));
        }
    }

    void PlayImpact(Vector3 position)
    {
        string soundName = kickAttack ?
            "KickImpact" : "PunchImpact";

        AudioClip clip = Resources.Load<AudioClip>(
            "CageKingsCombat/" + soundName
        );

        if (clip != null)
        {
            AudioSource source = GetComponent<AudioSource>();

            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
            }

            source.spatialBlend = 0f;
            source.playOnAwake = false;

            source.PlayOneShot(clip);
        }

        GameObject effect = Resources.Load<GameObject>(
            "CageKingsCombat/HitSpark"
        );

        if (effect != null)
        {
            GameObject instance = Instantiate(
                effect,
                position,
                Quaternion.identity
            );

            Destroy(instance, 1f);
        }
    }

    void CloseHitbox()
    {
        active = false;
        hitbox.enabled = false;
    }
}