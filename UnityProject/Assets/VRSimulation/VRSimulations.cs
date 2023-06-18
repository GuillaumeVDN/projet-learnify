using System;
using UnityEngine;
using VRSimulation.Elements;
using VRSimulation.Parameter;

namespace VRSimulation {
    [Serializable]
    public enum VRSimulationEnum {
        ExerciseForces = 0,
        ExerciseFunctions = 1,
    }
    
    public static class VRSimulationList {
        public static readonly Func<Simulation>[] SimulationBuilders = {
            // 0 (forces)
            () => {
                var cubeOrgin = new Vector3(0f, 1f, 0f);
                var paramCubeOrigin = new ParamVector3(cubeOrgin);
                var paramCubeDimensions = new ParamFloat("Dimensions du cube", 0.5f, minValue: 0.1f, maxValue: 1f);  // new ParamFloat(0.5f);
                var paramForce1Target = new ParamVector3("Cible de Vecteur de force 1", cubeOrgin + Vector3.up);
                var paramForce2Target = new ParamVector3("Cible de Vecteur de force 2", cubeOrgin + Vector3.left);
                var paramForce3Target = new ParamVector3("Cible de Vecteur de force 3", cubeOrgin + Vector3.left + Vector3.forward);

                var elemCube = new ElementCuboid("Cube", paramCubeOrigin, paramCubeDimensions, paramCubeDimensions, paramCubeDimensions);
                var elemForce1 = new ElementVector("Vecteur de force 1", paramCubeOrigin, paramForce1Target);
                var elemForce2 = new ElementVector("Vecteur de force 2", paramCubeOrigin, paramForce2Target);
                var elemForce3 = new ElementVector("Vecteur de force 3", paramCubeOrigin, paramForce3Target);

                return new Exercise(
                    "Exercice sur les vecteurs de forces",
                    parameters: new() { paramCubeOrigin, paramCubeDimensions, paramForce1Target, paramForce2Target, paramForce3Target },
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
            // 1 (functions)
            () => {
                var functionOrigin = new Vector3(0f, 1f, 0f);
                var paramFunctionOrigin = new ParamVector3(functionOrigin);
                var paramMinX = new ParamFloat("Min X", -10f, minValue: -25f, maxValue: 25f);
                var paramMaxX = new ParamFloat("Max X", 10f, minValue: -25f, maxValue: 25f);
                var paramMinY = new ParamFloat("Min Y", -10f, minValue: -25f, maxValue: 25f);
                var paramMaxY = new ParamFloat("Max Y", 10f, minValue: -25f, maxValue: 25f);
                var paramT = new ParamFloat("t", 0f, minValue: 0f, maxValue: 10f);
                var paramFormula = new ParamString("Formule", "cos(x + t) + sin(y + t)");
                var paramResolution = new ParamFloat("Résolution", 100f, minValue: 10f, maxValue: 250f);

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
