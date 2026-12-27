using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public float attackRange = 2.7f;
    public int damage = 1;
    public float attackCooldown = 0.55f;
    float nextAttackTime;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J)) Attack();
    }

    public void Attack()
    {
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        Vector3 center = transform.position + transform.forward * 1.35f
            + Vector3.up * 0.8f;
        Collider[] hits = Physics.OverlapSphere(center, attackRange * 0.5f);
        foreach (Collider hit in hits)
        {
            EnemyAI enemy = hit.GetComponentInParent<EnemyAI>();
            if (enemy) enemy.TakeDamage(damage);
        }
    }
}
