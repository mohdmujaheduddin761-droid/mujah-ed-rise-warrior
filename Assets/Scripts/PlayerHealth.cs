using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public bool IsDead { get; private set; }

    void Awake() { currentHealth = maxHealth; }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (currentHealth == 0)
        {
            IsDead = true;
            Debug.Log("MUJAHED DOWN — MISSION FAILED");
            MissionManager.NotifyPlayerDefeated();
        }
    }

    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
        IsDead = false;
    }
}
