using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [System.Serializable]
    public class MissionDefinition
    {
        public string title;
        [TextArea] public string objective;
        public int requiredEnemies;
    }

    public MissionDefinition[] missions;
    public int currentMissionIndex;
    int enemiesAtMissionStart;
    bool missionEnded;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        if (missions == null || missions.Length == 0)
            missions = DefaultMissions();
        BeginMission();
    }

    void Update()
    {
        if (missionEnded) return;
        int alive = FindObjectsOfType<EnemyAI>().Length;
        if (alive == 0 && enemiesAtMissionStart > 0)
        {
            missionEnded = true;
            Debug.Log("MISSION COMPLETE — " + missions[currentMissionIndex].title);
        }
    }

    void BeginMission()
    {
        missionEnded = false;
        enemiesAtMissionStart = FindObjectsOfType<EnemyAI>().Length;
        if (missions.Length > 0)
            Debug.Log("MISSION START: " + missions[currentMissionIndex].title
                + " — " + missions[currentMissionIndex].objective);
    }

    public void StartNextMission()
    {
        if (!missionEnded) return;
        currentMissionIndex++;
        if (currentMissionIndex >= missions.Length)
        {
            Debug.Log("CAMPAIGN FOUNDATION COMPLETE");
            currentMissionIndex = missions.Length - 1;
            return;
        }
        BeginMission();
    }

    public static void NotifyPlayerDefeated()
    {
        Debug.Log("MISSION FAILED — PLAYER DEFEATED");
    }

    MissionDefinition[] DefaultMissions()
    {
        return new MissionDefinition[]
        {
            new MissionDefinition { title = "01 — First Contact", objective = "Defeat the robot scouts.", requiredEnemies = 3 },
            new MissionDefinition { title = "02 — Broken Outpost", objective = "Secure the abandoned outpost.", requiredEnemies = 4 },
            new MissionDefinition { title = "03 — Signal Hunt", objective = "Destroy the signal guards.", requiredEnemies = 5 },
            new MissionDefinition { title = "04 — Steel Convoy", objective = "Stop the enemy convoy.", requiredEnemies = 6 },
            new MissionDefinition { title = "05 — The Core", objective = "Defeat the core guardian.", requiredEnemies = 1 }
        };
    }
}
