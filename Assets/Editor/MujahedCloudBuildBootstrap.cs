using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public class MujahedCloudBuildBootstrap : IPreprocessBuildWithReport
{
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = "Assets/Scenes/Mujahed_Mission01_Blockout.unity";

    public int callbackOrder { get { return -1000; } }

    static MujahedCloudBuildBootstrap()
    {
        EnsureBuildScene();
        EditorApplication.delayCall += EnsureBuildScene;
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureBuildScene();
    }

    private static void EnsureBuildScene()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        if (!File.Exists(ScenePath))
            CreateMissionScene();

        List<EditorBuildSettingsScene> scenes =
            new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        bool found = false;
        foreach (EditorBuildSettingsScene entry in scenes)
        {
            if (entry.path == ScenePath)
            {
                entry.enabled = true;
                found = true;
                break;
            }
        }

        if (!found)
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));

        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("MUJAHED: Mission 01 scene verified in Build Settings.");
    }

    private static void CreateMissionScene()
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject sun = new GameObject("Mission Directional Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        CreateBlock("Ground", new Vector3(0f, -0.5f, 12f),
            new Vector3(80f, 1f, 90f), new Color(0.20f, 0.23f, 0.26f));
        CreateBlock("Cover_Left", new Vector3(-6f, 1f, 9f),
            new Vector3(3f, 2f, 4f), new Color(0.31f, 0.33f, 0.35f));
        CreateBlock("Cover_Right", new Vector3(7f, 1f, 15f),
            new Vector3(4f, 2f, 3f), new Color(0.31f, 0.33f, 0.35f));
        CreateBlock("Ruined_Wall", new Vector3(0f, 2f, 28f),
            new Vector3(16f, 4f, 1.5f), new Color(0.27f, 0.29f, 0.31f));

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "MUJAHED_Player_Blockout";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        UnityEngine.Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.42f;
        player.AddComponent<PlayerController>();
        player.AddComponent<PlayerCombat>();
        player.AddComponent<PlayerHealth>();
        SetColor(player, new Color(0.08f, 0.13f, 0.20f));

        GameObject cameraGo = new GameObject("Main Camera");
        cameraGo.tag = "MainCamera";
        Camera camera = cameraGo.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        cameraGo.AddComponent<AudioListener>();
        CameraFollow follow = cameraGo.AddComponent<CameraFollow>();
        follow.target = player.transform;
        player.GetComponent<PlayerController>().cameraTransform = cameraGo.transform;

        CreateEnemy("Robot_Scout_01", new Vector3(-5f, 1f, 12f));
        CreateEnemy("Robot_Scout_02", new Vector3(5f, 1f, 19f));
        CreateEnemy("Robot_Guard_03", new Vector3(1f, 1f, 26f));

        new GameObject("Mission Manager").AddComponent<MissionManager>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CreateEnemy(string name, Vector3 position)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = name;
        enemy.transform.position = position;
        enemy.transform.localScale = new Vector3(1.1f, 1.2f, 1.1f);
        enemy.AddComponent<EnemyAI>();
        SetColor(enemy, new Color(0.10f, 0.38f, 0.48f));
    }

    private static void CreateBlock(string name, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = position;
        block.transform.localScale = scale;
        SetColor(block, color);
    }

    private static void SetColor(GameObject go, Color color)
    {
        Renderer renderer = go.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;

        Material material = new Material(shader);
        material.color = color;
        renderer.sharedMaterial = material;
    }
}
