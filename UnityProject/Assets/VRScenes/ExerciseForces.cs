using System;
using UnityEngine;
using VRSimulation.Elements;
using VRSimulation.Parameter;
using Simulation.Simulation;

namespace VRSimulation {
    /** An exercise where the student must set the correct force values so that it goes to
      * a designated area on play */
    public class ExerciseForces : ActiveSimulation {
        public ExerciseForces() {
            var paramCubeOrigin = new ParamVector3(Vector3.one);
            var paramCubeDimensions = new ParamFloat("Dimensions du cube", 0.3f, minValue: 0.1f, maxValue: 1f);  //new ParamFloat(1);
            var paramForce1Target = new ParamVector3("Cible de Vecteur de force 1", Vector3.up);
            var paramForce2Target = new ParamVector3("Cible de Vecteur de force 2", Vector3.up);
            var paramForce3Target = new ParamVector3("Cible de Vecteur de force 3", Vector3.up);

            var paramTestFloat1 = new ParamFloat("Paramètre 1", 0.5f, minValue: -1f, maxValue: 2f);
            var paramTestFloat2 = new ParamFloat("Paramètre 2", -0.5f, minValue: -4f, maxValue: 6f);
            var paramTestFloat3 = new ParamFloat("Paramètre 3", 25.5f, minValue: -1f, maxValue: 45f);
            var paramTestFloat4 = new ParamFloat("Paramètre 4", 0.5f, minValue: -1f, maxValue: 4f);

            var elemCube = new ElementCuboid("Cube", paramCubeOrigin, paramCubeDimensions, paramCubeDimensions, paramCubeDimensions);
            var elemForce1 = new ElementVector("Vecteur de force 1", paramCubeOrigin, paramForce1Target);
            var elemForce2 = new ElementVector("Vecteur de force 2", paramCubeOrigin, paramForce2Target);
            var elemForce3 = new ElementVector("Vecteur de force 3", paramCubeOrigin, paramForce3Target);

            vrSimulation = new Exercise(
                "Exercise on force vectors",
                parameters: new() { paramCubeOrigin, paramCubeDimensions, paramForce1Target, paramForce2Target, paramForce3Target,
                    paramTestFloat1, paramTestFloat2, paramTestFloat3, paramTestFloat4 },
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
        }
    }
}
