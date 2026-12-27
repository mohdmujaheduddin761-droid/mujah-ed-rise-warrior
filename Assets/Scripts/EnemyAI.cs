using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float detectRange = 14f;
    public float moveSpeed = 2.2f;
    public float attackRange = 1.7f;
    public int health = 3;
    public int contactDamage = 8;
    public float attackCooldown = 1.4f;

    Transform player;
    float nextAttackTime;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!player) return;
        Vector3 delta = player.position - transform.position;
        delta.y = 0f;
        float distance = delta.magnitude;
        if (distance > detectRange) return;

        if (delta.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(delta), 5f * Time.deltaTime);

        if (distance > attackRange)
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        else if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            PlayerHealth hp = player.GetComponent<PlayerHealth>();
            if (hp) hp.TakeDamage(contactDamage);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }
}
