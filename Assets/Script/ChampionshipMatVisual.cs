using UnityEngine;

public class ChampionshipMatVisual : MonoBehaviour
{
    public Material matMaterial;
    public float radius = 4.8f;
    public float surfaceHeight = 0.43f;
    public float rotationAngle = 22.5f;

    void Start()
    {
        CreateMat();
    }

    void CreateMat()
    {
        GameObject mat = new GameObject(
            "ChampionshipMatSurface"
        );

        mat.transform.SetParent(transform);

        mat.transform.position = new Vector3(
            0f, surfaceHeight, 0f
        );

        mat.transform.rotation = Quaternion.identity;

        MeshFilter filter =
            mat.AddComponent<MeshFilter>();

        MeshRenderer renderer =
            mat.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[9];
        Vector2[] uv = new Vector2[9];
        int[] triangles = new int[24];

        vertices[0] = Vector3.zero;
        uv[0] = new Vector2(0.5f, 0.5f);

        float extent = radius * Mathf.Cos(
            22.5f * Mathf.Deg2Rad
        );

        for (int i = 0; i < 8; i++)
        {
            float angle =
                (i * 45f + rotationAngle)
                * Mathf.Deg2Rad;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            vertices[i + 1] =
                new Vector3(x, 0f, z);

            uv[i + 1] = new Vector2(
                0.5f + x / (extent * 2f),
                0.5f + z / (extent * 2f)
            );

            int index = i * 3;

            triangles[index] = 0;
            triangles[index + 1] =
                ((i + 1) % 8) + 1;

            triangles[index + 2] = i + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        filter.mesh = mesh;

        if (matMaterial != null)
            renderer.sharedMaterial = matMaterial;
    }
}