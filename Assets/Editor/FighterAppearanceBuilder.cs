using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class FighterAppearanceBuilder
{
    [MenuItem("Cage Kings/Upgrade Fighter Appearance")]
    static void UpgradeFighters()
    {
        if (EditorApplication.isPlaying)
            return;

        if (SceneManager.GetActiveScene().name
            != "Gameplay")
        {
            Debug.LogWarning("Open Gameplay first.");
            return;
        }

        GameObject player = GameObject.Find("Player");
        GameObject opponent = GameObject.Find("Opponent");

        if (player == null || opponent == null)
        {
            Debug.LogError("Fighters not found.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(
            "Assets/FighterAppearance"))
        {
            AssetDatabase.CreateFolder(
                "Assets", "FighterAppearance"
            );
        }

        Material red = CreateMaterial(
            "RedGloves",
            new Color(0.8f, 0.02f, 0.04f)
        );

        Material blue = CreateMaterial(
            "BlueGloves",
            new Color(0.02f, 0.2f, 0.9f)
        );

        Material black = CreateMaterial(
            "BlackWristCuffs",
            new Color(0.025f, 0.025f, 0.025f)
        );

        AddGloves(player, red, black);
        AddGloves(opponent, blue, black);

        AssetDatabase.SaveAssets();

        EditorSceneManager.MarkSceneDirty(
            SceneManager.GetActiveScene()
        );
    }

    static void AddGloves(
        GameObject fighter,
        Material gloveMaterial,
        Material cuffMaterial)
    {
        Animator animator =
            fighter.GetComponentInChildren<Animator>();

        if (animator == null || !animator.isHuman)
        {
            Debug.LogWarning(
                fighter.name + " needs a Humanoid Animator."
            );
            return;
        }

        CreateGlove(
            animator,
            HumanBodyBones.LeftHand,
            HumanBodyBones.LeftLowerArm,
            HumanBodyBones.LeftMiddleProximal,
            gloveMaterial,
            cuffMaterial
        );

        CreateGlove(
            animator,
            HumanBodyBones.RightHand,
            HumanBodyBones.RightLowerArm,
            HumanBodyBones.RightMiddleProximal,
            gloveMaterial,
            cuffMaterial
        );

        Debug.Log(fighter.name + " appearance upgraded.");
    }

    static void CreateGlove(
        Animator animator,
        HumanBodyBones handBone,
        HumanBodyBones armBone,
        HumanBodyBones fingerBone,
        Material gloveMaterial,
        Material cuffMaterial)
    {
        Transform hand =
            animator.GetBoneTransform(handBone);

        Transform arm =
            animator.GetBoneTransform(armBone);

        Transform finger =
            animator.GetBoneTransform(fingerBone);

        if (hand == null || arm == null)
            return;

        Transform old = hand.Find("MMA_Glove");

        if (old != null)
            Undo.DestroyObjectImmediate(old.gameObject);

        old = hand.Find("WristCuff");

        if (old != null)
            Undo.DestroyObjectImmediate(old.gameObject);

        Vector3 direction = finger != null
            ? finger.position - hand.position
            : hand.position - arm.position;

        if (direction.sqrMagnitude < 0.00001f)
            direction = hand.position - arm.position;

        if (direction.sqrMagnitude < 0.00001f)
            return;

        direction.Normalize();

        float size = Mathf.Clamp(
            Vector3.Distance(
                hand.position, arm.position
            ) * 0.65f,
            0.085f,
            0.24f
        );

        Quaternion rotation =
            Quaternion.FromToRotation(
                Vector3.forward, direction
            );

        CreateAccessory(
            "MMA_Glove",
            hand,
            hand.position + direction * size * 0.28f,
            rotation,
            new Vector3(
                size * 0.85f,
                size * 0.72f,
                size * 1.2f
            ),
            gloveMaterial
        );

        CreateAccessory(
            "WristCuff",
            hand,
            hand.position - direction * size * 0.24f,
            rotation,
            new Vector3(
                size * 0.7f,
                size * 0.7f,
                size * 0.45f
            ),
            cuffMaterial
        );
    }

    static void CreateAccessory(
        string name,
        Transform parent,
        Vector3 position,
        Quaternion rotation,
        Vector3 scale,
        Material material)
    {
        GameObject obj =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );

        obj.name = name;
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.transform.localScale = scale;

        obj.transform.SetParent(parent, true);

        obj.GetComponent<Renderer>()
            .sharedMaterial = material;

        Object.DestroyImmediate(
            obj.GetComponent<Collider>()
        );

        Undo.RegisterCreatedObjectUndo(
            obj, "Create Fighter Accessory"
        );
    }

    static Material CreateMaterial(
        string name,
        Color color)
    {
        string path =
            "Assets/FighterAppearance/" + name + ".mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(
                path
            );

        if (material == null)
        {
            Shader shader = Shader.Find(
                "Universal Render Pipeline/Lit"
            );

            if (GraphicsSettings.currentRenderPipeline
                == null || shader == null)
            {
                shader = Shader.Find("Standard");
            }

            material = new Material(shader);

            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;

        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.3f);

        EditorUtility.SetDirty(material);

        return material;
    }
}