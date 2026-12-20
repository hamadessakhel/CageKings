using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;
using TMPro;

public class StadiumBuilder
{
    private static Material dark;
    private static Material concrete;
    private static Material gold;
    private static Material red;
    private static Material blue;

    [MenuItem("Cage Kings/Build Professional Stadium")]
    public static void BuildStadium()
    {
        if (EditorApplication.isPlaying)
            return;

        if (UnityEngine.SceneManagement.SceneManager
            .GetActiveScene().name != "Gameplay")
        {
            EditorUtility.DisplayDialog(
                "Cage Kings",
                "Open the Gameplay scene first.",
                "OK"
            );
            return;
        }

        GameObject old = GameObject.Find(
            "ProfessionalStadium"
        );

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        if (!AssetDatabase.IsValidFolder(
            "Assets/StadiumAssets"))
        {
            AssetDatabase.CreateFolder(
                "Assets", "StadiumAssets"
            );
        }

        GameObject stadium = new GameObject(
            "ProfessionalStadium"
        );

        Transform root = stadium.transform;

        dark = MakeMaterial(
            "StadiumDark",
            new Color(0.06f, 0.07f, 0.09f)
        );

        concrete = MakeMaterial(
            "StadiumSeats",
            new Color(0.13f, 0.15f, 0.19f)
        );

        gold = MakeMaterial(
            "StadiumGold",
            new Color(1f, 0.72f, 0.15f),
            true
        );

        red = MakeMaterial(
            "RedCorner",
            new Color(0.85f, 0.04f, 0.08f)
        );

        blue = MakeMaterial(
            "BlueCorner",
            new Color(0.03f, 0.25f, 0.95f)
        );

        // Stadium surroundings

        Box("StadiumFloor",
            new Vector3(0, -0.35f, 3),
            new Vector3(32, 0.4f, 34),
            dark, root);

        Box("BackWall",
            new Vector3(0, 3.5f, 14),
            new Vector3(30, 7, 0.5f),
            dark, root);

        Box("LeftWall",
            new Vector3(-15, 3, 5),
            new Vector3(0.5f, 6, 20),
            dark, root);

        Box("RightWall",
            new Vector3(15, 3, 5),
            new Vector3(0.5f, 6, 20),
            dark, root);

        // Stadium seating

        for (int row = 0; row < 4; row++)
        {
            float h = 0.55f + row * 0.65f;
            float z = 6.5f + row * 1.8f;

            Box("AudienceStand_" + row,
                new Vector3(0, h / 2, z),
                new Vector3(25, h, 1.7f),
                concrete, root);

            Box("LEDStrip_" + row,
                new Vector3(0, h - 0.1f, z - 0.86f),
                new Vector3(25, 0.05f, 0.05f),
                gold, root);
        }

        // Arena corners

        Box("RedCornerPad",
            new Vector3(-5, 1.35f, 0),
            new Vector3(0.28f, 1.9f, 0.28f),
            red, root);

        Box("BlueCornerPad",
            new Vector3(5, 1.35f, 0),
            new Vector3(0.28f, 1.9f, 0.28f),
            blue, root);

        // Championship sign

        Box("ChampionshipBoard",
            new Vector3(0, 4.4f, 13.5f),
            new Vector3(15, 1.6f, 0.2f),
            dark, root);

        GameObject title = new GameObject(
            "ChampionshipTitle"
        );

        title.transform.SetParent(root);
        title.transform.position =
            new Vector3(0, 4.4f, 13.35f);

        TextMeshPro text =
            title.AddComponent<TextMeshPro>();

        text.text = "CAGE KINGS";
        text.fontSize = 10;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 0.78f, 0.2f);

        text.rectTransform.sizeDelta =
            new Vector2(15, 2);

        // Generate optimized audience

        BuildAudience(root);

        // Professional arena lights

        CreateSpotlight(
            "RedSideLight",
            new Vector3(-5, 7, 2),
            new Color(1f, 0.75f, 0.7f),
            root
        );

        CreateSpotlight(
            "BlueSideLight",
            new Vector3(5, 7, 2),
            new Color(0.65f, 0.8f, 1f),
            root
        );

        RenderSettings.ambientMode =
            AmbientMode.Flat;

        RenderSettings.ambientLight =
            new Color(0.35f, 0.37f, 0.42f);

        Camera cam = Camera.main;

        if (cam != null)
        {
            Undo.RecordObject(cam, "Stadium Camera");

            cam.clearFlags =
                CameraClearFlags.SolidColor;

            cam.backgroundColor =
                new Color(0.025f, 0.03f, 0.045f);
        }

        Undo.RegisterCreatedObjectUndo(
            stadium, "Create MMA Stadium"
        );

        AssetDatabase.SaveAssets();

        EditorSceneManager.MarkSceneDirty(
            stadium.scene
        );

        EditorSceneManager.SaveScene(
            stadium.scene
        );

        Selection.activeGameObject = stadium;

        Debug.Log(
            "CAGE KINGS stadium created successfully!"
        );
    }

    static Material MakeMaterial(
        string name,
        Color color,
        bool glow = false)
    {
        string path =
            "Assets/StadiumAssets/" + name + ".mat";

        Material mat =
            AssetDatabase.LoadAssetAtPath<Material>(
                path
            );

        if (mat == null)
        {
            Shader shader = Shader.Find(
                "Universal Render Pipeline/Lit"
            );

            if (GraphicsSettings.currentRenderPipeline
                == null || shader == null)
            {
                shader = Shader.Find("Standard");
            }

            mat = new Material(shader);

            AssetDatabase.CreateAsset(mat, path);
        }

        mat.color = color;

        if (glow &&
            mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");

            mat.SetColor(
                "_EmissionColor", color * 1.5f
            );
        }

        EditorUtility.SetDirty(mat);

        return mat;
    }

    static void Box(
        string name,
        Vector3 position,
        Vector3 scale,
        Material material,
        Transform parent)
    {
        GameObject obj =
            GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

        obj.name = name;

        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>()
            .sharedMaterial = material;

        Object.DestroyImmediate(
            obj.GetComponent<Collider>()
        );

        obj.isStatic = true;
    }

    static void CreateSpotlight(
        string name,
        Vector3 position,
        Color color,
        Transform parent)
    {
        GameObject obj = new GameObject(name);

        obj.transform.SetParent(parent);
        obj.transform.position = position;

        obj.transform.LookAt(
            new Vector3(0, 0.5f, 0)
        );

        Light light = obj.AddComponent<Light>();

        light.type = LightType.Spot;
        light.color = color;
        light.intensity = 3f;
        light.range = 18f;
        light.spotAngle = 85f;
        light.shadows = LightShadows.None;
    }

    static void BuildAudience(Transform parent)
    {
        Material[] colors =
        {
            MakeMaterial("CrowdGray",
                new Color(0.25f, 0.27f, 0.32f)),

            MakeMaterial("CrowdBlue",
                new Color(0.12f, 0.20f, 0.35f)),

            MakeMaterial("CrowdRed",
                new Color(0.35f, 0.12f, 0.15f)),

            MakeMaterial("CrowdSkin",
                new Color(0.48f, 0.36f, 0.28f))
        };

        List<CombineInstance>[] groups =
            new List<CombineInstance>[4];

        for (int i = 0; i < 4; i++)
        {
            groups[i] =
                new List<CombineInstance>();
        }

        GameObject temporary =
            GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

        Mesh cube = temporary
            .GetComponent<MeshFilter>()
            .sharedMesh;

        System.Random random =
            new System.Random(25);

        for (int row = 0; row < 4; row++)
        {
            float height =
                0.55f + row * 0.65f;

            float z = 6.5f + row * 1.8f;

            for (int seat = 0; seat < 25; seat++)
            {
                float x = -12f + seat;

                int color = random.Next(0, 3);

                CombineInstance body =
                    new CombineInstance();

                body.mesh = cube;

                body.transform = Matrix4x4.TRS(
                    new Vector3(
                        x, height + 0.32f, z
                    ),
                    Quaternion.identity,
                    new Vector3(0.38f, 0.6f, 0.3f)
                );

                groups[color].Add(body);

                CombineInstance head =
                    new CombineInstance();

                head.mesh = cube;

                head.transform = Matrix4x4.TRS(
                    new Vector3(
                        x, height + 0.78f, z
                    ),
                    Quaternion.identity,
                    new Vector3(0.25f, 0.28f, 0.25f)
                );

                groups[3].Add(head);
            }
        }

        for (int i = 0; i < 4; i++)
        {
            string path =
                "Assets/StadiumAssets/Crowd_" +
                i + ".asset";

            Mesh mesh =
                AssetDatabase.LoadAssetAtPath<Mesh>(
                    path
                );

            if (mesh == null)
            {
                mesh = new Mesh();

                AssetDatabase.CreateAsset(mesh, path);
            }

            mesh.Clear();

            mesh.CombineMeshes(
                groups[i].ToArray(), true, true
            );

            EditorUtility.SetDirty(mesh);

            GameObject crowd =
                new GameObject("AudienceGroup_" + i);

            crowd.transform.SetParent(parent, false);

            crowd.AddComponent<MeshFilter>()
                .sharedMesh = mesh;

            MeshRenderer renderer =
                crowd.AddComponent<MeshRenderer>();

            renderer.sharedMaterial = colors[i];

            renderer.shadowCastingMode =
                ShadowCastingMode.Off;

            crowd.isStatic = true;
        }

        Object.DestroyImmediate(temporary);
    }
}