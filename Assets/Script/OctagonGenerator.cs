using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class OctagonGenerator : MonoBehaviour
{
    public float radius = 5f;
    public float height = 0.4f;

    void Awake()
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[18];
        int[] triangles = new int[96];

        for (int i = 0; i < 8; i++)
        {
            float angle = (i * 45f + 22.5f) * Mathf.Deg2Rad;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            vertices[i] = new Vector3(x, height / 2, z);
            vertices[i + 8] = new Vector3(x, -height / 2, z);
        }

        vertices[16] = new Vector3(0, height / 2, 0);
        vertices[17] = new Vector3(0, -height / 2, 0);

        int t = 0;

        for (int i = 0; i < 8; i++)
        {
            int next = (i + 1) % 8;

            triangles[t++] = 16;
            triangles[t++] = next;
            triangles[t++] = i;

            triangles[t++] = 17;
            triangles[t++] = i + 8;
            triangles[t++] = next + 8;

            triangles[t++] = i;
            triangles[t++] = next;
            triangles[t++] = i + 8;

            triangles[t++] = next;
            triangles[t++] = next + 8;
            triangles[t++] = i + 8;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;

        MeshCollider collider = GetComponent<MeshCollider>();

        if (collider == null)
            collider = gameObject.AddComponent<MeshCollider>();

        collider.sharedMesh = mesh;
    }
}