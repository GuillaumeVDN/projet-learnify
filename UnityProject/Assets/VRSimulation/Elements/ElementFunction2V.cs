using System.Collections.Generic;
using UnityEngine;
using Utils;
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
        
        private readonly float xWidth;
        private readonly float yWidth;
        public const int resolution = 50;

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
            var mesh = new Mesh();
            
            // replace parameter chars with float values in formula
            var formula = Formula;
            foreach (var (param, value) in FunctionParameters)
                formula = Formula.Replace(param.ToString(), value.CurrentValue.Value.ToString("F"));

            // Calculate the step size between each vertex
            float xStepSize = xWidth / resolution;
            float yStepSize = yWidth / resolution;

            // Calculate the number of vertices needed
            int vertexCount = (resolution + 1) * (resolution + 1);
            var vertices = new Vector3[vertexCount];
            var triangles = new int[resolution * resolution * 6];

            // Generate the vertices and triangles
            int triangleIndex = 0;
            for (int x = (int) MinX.CurrentValue.Value; x <= resolution + xWidth; x++) {
                for (int y = (int) MinY.CurrentValue.Value; y <= resolution + yWidth; y++) {
                    float xPos = (x * xStepSize) - (xWidth / 2f);
                    float yPos = (y * yStepSize) - (yWidth / 2f);
                    float zPos = CalculateFunction(formula, xPos, yPos);  // calculate the z-coordinate based on the mathematical function

                    if (x * (resolution + 1) + y < vertices.Length) {
                        vertices[x * (resolution + 1) + y] = new Vector3(xPos, zPos, yPos);

                        if (x < resolution && y < resolution) {
                            triangles[triangleIndex] = x * (resolution + 1) + y;
                            triangles[triangleIndex + 1] = x * (resolution + 1) + y + 1;
                            triangles[triangleIndex + 2] = (x + 1) * (resolution + 1) + y;

                            triangles[triangleIndex + 3] = (x + 1) * (resolution + 1) + y;
                            triangles[triangleIndex + 4] = x * (resolution + 1) + y + 1;
                            triangles[triangleIndex + 5] = (x + 1) * (resolution + 1) + y + 1;

                            triangleIndex += 6;
                        }
                    }
                }
            }

            // Assign the vertices and triangles to the mesh
            mesh.vertices = vertices;
            mesh.triangles = triangles;

            // Recalculate the normals to ensure proper shading
            mesh.RecalculateNormals();

            return new RenderedMesh(mesh);
        }

        private static float CalculateFunction(string formula, float x, float y) {
            var str = formula.Trim().ToLower()
                .Replace("x", x.ToString("F"))
                .Replace("y", y.ToString("F"));

            return (float) new Calculation(str).Parse();
        }
    }
}
