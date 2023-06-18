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

            vrSimulation = new Exercise(
                "Exercise on force vectors",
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
        }
    }
}
