using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MujahedProjectSetup
{
    const string SceneFolder = "Assets/Scenes";
    const string ScenePath = "Assets/Scenes/Mujahed_Mission01_Blockout.unity";

    [MenuItem("MUJAHED/Generate Complete Starter Scene")]
    public static void GenerateStarterScene()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject lightGo = new GameObject("Mission Directional Light");
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightGo.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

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
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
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

        GameObject manager = new GameObject("Mission Manager");
        manager.AddComponent<MissionManager>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("MUJAHED",
            "Starter mission scene generated. This is a greybox: capsules and blocks are placeholders, not final 3D art.",
            "OK");
    }

    static void CreateEnemy(string name, Vector3 position)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = name;
        enemy.transform.position = position;
        enemy.transform.localScale = new Vector3(1.1f, 1.2f, 1.1f);
        enemy.AddComponent<EnemyAI>();
        SetColor(enemy, new Color(0.10f, 0.38f, 0.48f));
    }

    static void CreateBlock(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = position;
        block.transform.localScale = scale;
        SetColor(block, color);
    }

    static void SetColor(GameObject go, Color color)
    {
        Renderer renderer = go.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = color;
        renderer.sharedMaterial = mat;
    }
}
