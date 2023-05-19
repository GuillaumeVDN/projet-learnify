using UnityEngine;

public class MeshGenerator : MonoBehaviour
{
    public float width = 10f;
    public float height = 10f;
    public int resolution = 50;

    private MeshFilter meshFilter;

    private void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        GenerateMesh();
    }

    private void GenerateMesh()
    {
        Mesh mesh = new Mesh();

        // Calculate the step size between each vertex
        float stepSize = width / resolution;

        // Calculate the number of vertices needed
        int vertexCount = (resolution + 1) * (resolution + 1);

        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[resolution * resolution * 6];

        int triangleIndex = 0;

        // Generate the vertices and triangles
        for (int x = 0; x <= resolution; x++)
        {
            for (int y = 0; y <= resolution; y++)
            {
                float xPos = (x * stepSize) - (width / 2f);
                float yPos = (y * stepSize) - (height / 2f);
                float zPos = CalculateFunction(xPos, yPos); // Calculate the z-coordinate based on your mathematical function

                vertices[x * (resolution + 1) + y] = new Vector3(xPos, zPos, yPos);

                if (x < resolution && y < resolution)
                {
                    triangles[triangleIndex] = x * (resolution + 1) + y;
                    triangles[triangleIndex + 1] = (x + 1) * (resolution + 1) + y;
                    triangles[triangleIndex + 2] = x * (resolution + 1) + y + 1;

                    triangles[triangleIndex + 3] = (x + 1) * (resolution + 1) + y;
                    triangles[triangleIndex + 4] = (x + 1) * (resolution + 1) + y + 1;
                    triangles[triangleIndex + 5] = x * (resolution + 1) + y + 1;

                    triangleIndex += 6;
                }
            }
        }

        // Assign the vertices and triangles to the mesh
        mesh.vertices = vertices;
        mesh.triangles = triangles;

        // Recalculate the normals to ensure proper shading
        mesh.RecalculateNormals();

        // Assign the generated mesh to the MeshFilter component
        meshFilter.mesh = mesh;
    }

    private float CalculateFunction(float x, float y)
    {
        /*
        float radius = Mathf.Sqrt(x * x + y * y);
        float z = Mathf.Sin(radius) / radius; // Example complex function

        return z;*/
        
        // Define your mathematical function here
        // For example, return Mathf.Sin(x) + Mathf.Cos(y);

        return Mathf.Pow(x, 2); // Default function that returns zero, replace with your function
    }
}
