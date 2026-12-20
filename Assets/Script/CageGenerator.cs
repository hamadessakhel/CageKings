using UnityEngine;

public class CageGenerator : MonoBehaviour
{
    public float radius = 5f;
    public float cageHeight = 2.5f;
    public float floorHeight = 0.4f;

    public Material pillarMaterial;
    public Material fenceMaterial;

    void Start()
    {
        for (int i = 0; i < 8; i++)
        {
            float angle = (i * 45f + 22.5f) * Mathf.Deg2Rad;
            float nextAngle = ((i + 1) * 45f + 22.5f) * Mathf.Deg2Rad;

            Vector3 start = new Vector3(
                Mathf.Cos(angle) * radius,
                floorHeight,
                Mathf.Sin(angle) * radius
            );

            Vector3 end = new Vector3(
                Mathf.Cos(nextAngle) * radius,
                floorHeight,
                Mathf.Sin(nextAngle) * radius
            );

            // Black padded pillars
            CreateBar(
                "Pillar_" + i,
                start,
                start + Vector3.up * cageHeight,
                0.22f,
                pillarMaterial
            );

            // Bottom rail
            CreateBar(
                "BottomRail_" + i,
                start,
                end,
                0.12f,
                pillarMaterial
            );

            // Top rail
            CreateBar(
                "TopRail_" + i,
                start + Vector3.up * cageHeight,
                end + Vector3.up * cageHeight,
                0.15f,
                pillarMaterial
            );

            // Visible fence bars
            for (int j = 1; j < 20; j++)
            {
                Vector3 point = Vector3.Lerp(
                    start, end, j / 20f
                );

                CreateBar(
                    "FenceBar",
                    point,
                    point + Vector3.up * cageHeight,
                    0.025f,
                    fenceMaterial
                );
            }

            // Horizontal fence bars
            for (int j = 1; j < 12; j++)
            {
                Vector3 offset = Vector3.up *
                    (cageHeight * j / 12f);

                CreateBar(
                    "HorizontalFence",
                    start + offset,
                    end + offset,
                    0.025f,
                    fenceMaterial
                );
            }

            // Invisible physical boundary
            GameObject wall = new GameObject(
                "CageBoundary_" + i
            );

            wall.transform.SetParent(transform, false);

            wall.transform.localPosition =
                (start + end) / 2 +
                Vector3.up * cageHeight / 2;

            wall.transform.localRotation =
                Quaternion.LookRotation(end - start);

            BoxCollider col = wall.AddComponent<BoxCollider>();

            col.size = new Vector3(
                0.15f,
                cageHeight,
                Vector3.Distance(start, end)
            );
        }
    }

    void CreateBar(string barName, Vector3 start,
        Vector3 end, float thickness, Material mat)
    {
        GameObject bar = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        bar.name = barName;
        bar.transform.SetParent(transform, false);

        bar.transform.localPosition = (start + end) / 2;

        bar.transform.localRotation =
            Quaternion.FromToRotation(Vector3.up, end - start);

        bar.transform.localScale = new Vector3(
            thickness,
            Vector3.Distance(start, end),
            thickness
        );

        bar.GetComponent<Renderer>().sharedMaterial = mat;

        Destroy(bar.GetComponent<BoxCollider>());
    }
}