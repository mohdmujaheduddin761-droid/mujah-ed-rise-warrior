using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public float attackRange = 2.5f;
    public int damage = 1;
    public KeyCode attackKey = KeyCode.J;

    void Update()
    {
        if (Input.GetKeyDown(attackKey)) Attack();
    }

    public void Attack()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward * 1.2f, attackRange * 0.5f);
        foreach (Collider hit in hits)
        {
            EnemyAI enemy = hit.GetComponent<EnemyAI>();
            if (enemy) enemy.TakeDamage(damage);
        }
    }
}
