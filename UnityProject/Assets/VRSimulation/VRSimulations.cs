using System;
using UnityEngine;
using VRSimulation.Elements;
using VRSimulation.Parameter;

namespace VRSimulation {
    [Serializable]
    public enum VRSimulationEnum {
        ExerciseForces = 1,
        SimulationFunctions = 3,
    }
    
    public static class VRSimulationList {
        public static readonly Func<Simulation>[] SimulationBuilders = {
            // 1 (forces)
            () => {
                var cubeOrigin = new Vector3(0f, 1f, -2f);
                var paramCubeOrigin = new ParamVector3(cubeOrigin);
                var paramCubeDimensions = new ParamFloat(0.5f);
                var paramForceMultiplier = new ParamFloat("Multiplicateur de force", 5f, minValue: 1f, maxValue: 10f);
                var paramForce1Target = new ParamVector3("Cible de Vecteur de force 1", cubeOrigin + Vector3.up / 2f);
                var paramForce2Target = new ParamVector3("Cible de Vecteur de force 2", cubeOrigin + Vector3.forward / 2f);
                var paramForce3Target = new ParamVector3("Cible de Vecteur de force 3", cubeOrigin + Vector3.left / 2f);

                var elemCube = new ElementCuboid("Cube", paramCubeOrigin, paramCubeDimensions, paramCubeDimensions, paramCubeDimensions);
                var elemForce1 = new ElementVector("Vecteur de force 1", paramCubeOrigin, paramForce1Target, paramForceMultiplier);
                var elemForce2 = new ElementVector("Vecteur de force 2", paramCubeOrigin, paramForce2Target, paramForceMultiplier);
                var elemForce3 = new ElementVector("Vecteur de force 3", paramCubeOrigin, paramForce3Target, paramForceMultiplier);

                return new Exercise(
                    "Exercice sur les vecteurs de forces",
                    parameters: new() { paramCubeOrigin, paramCubeDimensions, paramForceMultiplier, paramForce1Target, paramForce2Target, paramForce3Target },
                    elements: new() { elemCube, elemForce1, elemForce2, elemForce3 },
                    steps: new() {
                        new Step(applyBindings: new() {
                            // apply forces to cube when we start the exercise
                            { elemForce1, elemCube },
                            { elemForce2, elemCube },
                            { elemForce3, elemCube }
                        })
                    },
                    validate: () => throw new NotImplementedException());
            },
            // 2 (none)
            null,
            // 3 (functions)
            () => {
                var functionOrigin = new Vector3(0f, 1f, 0f);
                var paramFunctionOrigin = new ParamVector3(functionOrigin);
                var paramMinX = new ParamFloat("Min X", -10f, minValue: -50f, maxValue: 50f);
                var paramMaxX = new ParamFloat("Max X", 10f, minValue: -50f, maxValue: 50f);
                var paramMinY = new ParamFloat("Min Y", -10f, minValue: -50f, maxValue: 50f);
                var paramMaxY = new ParamFloat("Max Y", 10f, minValue: -50f, maxValue: 50f);
                var paramT = new ParamFloat("t", 0f, minValue: 0f, maxValue: 10f);
                var paramFormula = new ParamString("Formule", "cos(x + t) + sin(y + t)");
                var paramResolution = new ParamFloat("Résolution", 100f, minValue: 10f, maxValue: 150f);

                var elemFunction = new ElementFunction2V("Fonction", paramFunctionOrigin,
                    paramMinX, paramMaxX, paramMinY, paramMaxY, new() { { 't', paramT } }, paramFormula, paramResolution);

                return new Simulation(
                    "Exercice sur les fonctions à deux variables",
                    parameters: new() { paramFunctionOrigin, paramMinX, paramMaxX, paramMinY, paramMaxY, paramT, paramFormula, paramResolution },
                    elements: new() { elemFunction }
                );
            }
        };
    }
}
