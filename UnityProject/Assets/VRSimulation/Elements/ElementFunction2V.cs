using System.Collections.Generic;
using UnityEngine;
using VRSimulation.Parameter;
using VRSimulation.Render;

namespace VRSimulation.Elements {
    /** An element that will generate a 3D mesh from a formula and its various parameters */
    public class ElementFunction2V : Element {
        /** The X range of this function */
        public readonly ParamFloat MinX;
        public readonly ParamFloat MaxX;

        /** The Y range of this function */
        public readonly ParamFloat MinY;
        public readonly ParamFloat MaxY;

        /** The optional parameter of this function */
        public readonly Dictionary<char, ParamFloat> FunctionParameters;
        
        /** The formula used to compute this function */
        public readonly string Formula;
        
        private float xWidth;
        private float yWidth;
        public readonly int resolution = 50;

        public ElementFunction2V(string name, ParamVector3 origin,
            ParamFloat minX, ParamFloat maxX, ParamFloat minY, ParamFloat maxY, Dictionary<char, ParamFloat> functionParameters, string formula
        ) : base(name, origin) {
            Parameters.Add(MinX = minX);
            Parameters.Add(MaxX = maxX);
            Parameters.Add(MinY = minY);
            Parameters.Add(MaxY = maxY);
            Parameters.AddRange((FunctionParameters = functionParameters).Values);
            
            xWidth = MaxX.CurrentValue.Value - MinX.CurrentValue.Value;
            yWidth = MaxY.CurrentValue.Value - MinY.CurrentValue.Value;
            Formula = formula;
        }

        public override RenderedObject BuildRendered() {
            throw new System.NotImplementedException();
        }

        //Mesh generation
        private void GenerateMesh() {
            Mesh mesh = new Mesh();

            // Calculate the step size between each vertex
            float xStepSize = xWidth / resolution;
            float yStepSize = yWidth / resolution;

            // Calculate the number of vertices needed
            int vertexCount = (resolution + 1) * (resolution + 1);

            Vector3[] vertices = new Vector3[vertexCount];
            int[] triangles = new int[resolution * resolution * 6];

            int triangleIndex = 0;

            // Generate the vertices and triangles
            for (int x = (int) MinX.CurrentValue.Value; x <= resolution + xWidth; x++)
            {
                for (int y = (int) MinY.CurrentValue.Value; y <= resolution + yWidth; y++)
                {
                    float xPos = (x * xStepSize) - (xWidth / 2f);
                    float yPos = (y * yStepSize) - (yWidth / 2f);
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
            //meshFilter.mesh = mesh;
            
            //TODO: Add mesh to scene
        }


        private float CalculateFunction(float x, float y) {
            /*
            float radius = Mathf.Sqrt(x * x + y * y);
            float z = Mathf.Sin(radius) / radius; // Example complex function

            return z;*/
            
            // Define your mathematical function here
            // For example, return Mathf.Sin(x) + Mathf.Cos(y);

            return Mathf.Pow(x, 2); // Default function that returns zero, replace with your function
        }
        
    }
}