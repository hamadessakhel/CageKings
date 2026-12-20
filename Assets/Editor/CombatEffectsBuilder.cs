using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public class CombatEffectsBuilder
{
    [MenuItem("Cage Kings/Generate Combat Effects")]
    public static void GenerateEffects()
    {
        string folder = "Assets/Resources/CageKingsCombat";

        Directory.CreateDirectory(folder);

        GenerateSound(
            folder + "/PunchImpact.wav",
            0.18f, 120f, false
        );

        GenerateSound(
            folder + "/KickImpact.wav",
            0.28f, 65f, true
        );

        AssetDatabase.Refresh();

        GameObject effect = new GameObject("HitSpark");

        ParticleSystem particles =
            effect.AddComponent<ParticleSystem>();

        particles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        var main = particles.main;

        main.loop = false;
        main.duration = 0.2f;
        main.startLifetime = 0.25f;
        main.startSpeed = 2.5f;
        main.startSize = 0.07f;
        main.startColor = new Color(1f, 0.7f, 0.1f);
        main.maxParticles = 20;
        main.playOnAwake = true;

        main.stopAction =
            ParticleSystemStopAction.Destroy;

        var emission = particles.emission;

        emission.rateOverTime = 0;

        emission.SetBursts(
            new ParticleSystem.Burst[]
            {
                new ParticleSystem.Burst(0f, 12)
            }
        );

        var shape = particles.shape;

        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.08f;

        Shader shader = Shader.Find(
            "Universal Render Pipeline/Particles/Unlit"
        );

        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");

        if (shader != null)
        {
            string materialPath =
                folder + "/HitSparkMaterial.mat";

            Material material =
                AssetDatabase.LoadAssetAtPath<Material>(
                    materialPath
                );

            if (material == null)
            {
                material = new Material(shader);

                AssetDatabase.CreateAsset(
                    material, materialPath
                );
            }

            effect.GetComponent<ParticleSystemRenderer>()
                .sharedMaterial = material;
        }

        PrefabUtility.SaveAsPrefabAsset(
            effect, folder + "/HitSpark.prefab"
        );

        Object.DestroyImmediate(effect);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Combat sounds and impact prefab created!");
    }

    static void GenerateSound(
        string path,
        float duration,
        float frequency,
        bool heavy)
    {
        int sampleRate = 22050;
        int count = Mathf.RoundToInt(
            sampleRate * duration
        );

        System.Random random =
            new System.Random(heavy ? 73 : 21);

        using (BinaryWriter writer =
            new BinaryWriter(File.Create(path)))
        {
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + count * 2);
            writer.Write(Encoding.ASCII.GetBytes("WAVE"));

            writer.Write(Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(sampleRate);
            writer.Write(sampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);

            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(count * 2);

            for (int i = 0; i < count; i++)
            {
                float time = (float)i / sampleRate;

                float envelope =
                    Mathf.Exp(-time * 20f);

                float noise =
                    (float)(random.NextDouble() * 2 - 1);

                float wave = Mathf.Sin(
                    2f * Mathf.PI * frequency * time
                );

                float sample =
                    (wave * 0.65f + noise * 0.3f)
                    * envelope;

                writer.Write((short)(
                    Mathf.Clamp(sample, -1f, 1f) * 32767
                ));
            }
        }
    }
}