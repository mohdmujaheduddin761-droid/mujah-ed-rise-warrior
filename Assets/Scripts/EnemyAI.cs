using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float detectRange = 12f;
    public float moveSpeed = 2.2f;
    public int health = 3;
    Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!player) return;
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= detectRange)
        {
            Vector3 dir = player.position - transform.position; dir.y = 0;
            if (dir.sqrMagnitude > 0.1f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 5f * Time.deltaTime);
                transform.position += transform.forward * moveSpeed * Time.deltaTime;
            }
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }
}
