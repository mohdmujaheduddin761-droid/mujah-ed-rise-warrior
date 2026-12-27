using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int enemiesRemaining;
    void Start() { enemiesRemaining = FindObjectsOfType<EnemyAI>().Length; }
    void Update()
    {
        int alive = FindObjectsOfType<EnemyAI>().Length;
        if (alive != enemiesRemaining)
        {
            enemiesRemaining = alive;
            if (alive == 0) Debug.Log("MISSION COMPLETE — AREA SECURED");
        }
    }
}
