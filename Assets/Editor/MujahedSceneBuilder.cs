using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MujahedSceneBuilder
{
    const string ScenePath = "Assets/Scenes/MujahedMission01.unity";

    [MenuItem("MUJAHED/Build Mission 01 Scene")]
    public static void BuildMission01()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Lighting and ground.
        GameObject lightObject = new GameObject("Mission Sun");
        Light sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Mission Ground";
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(80f, 1f, 80f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(
            "Ground Material", new Color(0.22f, 0.25f, 0.28f));

        // Simple blockout structures to make the first test area navigable.
        CreateBlock("Cover A", new Vector3(5f, 1f, 7f), new Vector3(4f, 2f, 2f));
        CreateBlock("Cover B", new Vector3(-6f, 1f, 11f), new Vector3(2f, 2f, 5f));
        CreateBlock("Ruined Wall", new Vector3(0f, 1.5f, 19f), new Vector3(14f, 3f, 1.5f));
        CreateBlock("Cover C", new Vector3(8f, 1f, 25f), new Vector3(5f, 2f, 2f));

        // Player blockout. Replace this capsule with the final MUJAHED model later.
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "MUJAHED_Player_Blockout";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.05f, 0f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.42f;
        characterController.center = new Vector3(0f, 0f, 0f);
        player.AddComponent<PlayerController>();
        player.AddComponent<PlayerCombat>();
        player.GetComponent<Renderer>().sharedMaterial = MakeMaterial(
            "Player Blockout Material", new Color(0.08f, 0.12f, 0.18f));

        // Main camera and follow behaviour.
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 250f;
        cameraObject.AddComponent<AudioListener>();
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.offset = new Vector3(0f, 4.2f, -6.5f);
        follow.smooth = 8f;
        player.GetComponent<PlayerController>().cameraTransform = cameraObject.transform;

        // Three robot blockout enemies. Replace visuals with designed robot assets later.
        CreateEnemy("Robot Scout 01", new Vector3(-5f, 1f, 12f));
        CreateEnemy("Robot Scout 02", new Vector3(5f, 1f, 17f));
        CreateEnemy("Robot Guard 03", new Vector3(0f, 1f, 26f));

        GameObject manager = new GameObject("Mission Manager");
        manager.AddComponent<GameManager>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MUJAHED Mission 01 blockout scene created and added to Build Settings.");
        EditorUtility.DisplayDialog(
            "MUJAHED — Mission 01",
            "Mission 01 blockout scene created. This is a playable greybox foundation, not the final realistic art.",
            "OK");
    }

    static void CreateBlock(string objectName, Vector3 position, Vector3 scale)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = objectName;
        block.transform.position = position;
        block.transform.localScale = scale;
        block.GetComponent<Renderer>().sharedMaterial = MakeMaterial(
            "Environment Block Material", new Color(0.30f, 0.32f, 0.34f));
    }

    static void CreateEnemy(string objectName, Vector3 position)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = objectName;
        enemy.transform.position = position;
        enemy.transform.localScale = new Vector3(1.15f, 1.2f, 1.15f);
        enemy.AddComponent<EnemyAI>();
        enemy.GetComponent<Renderer>().sharedMaterial = MakeMaterial(
            "Robot Blockout Material", new Color(0.12f, 0.38f, 0.48f));
    }

    static Material MakeMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = materialName;
        material.color = color;
        return material;
    }
}
