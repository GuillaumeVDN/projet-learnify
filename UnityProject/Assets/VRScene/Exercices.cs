using System;
using UnityEngine;
using VRScene.Elements;
using VRScene.Parameter;
using VRScene.Scene;

namespace VRScene {
    public class Exercices {
        /** An exercise where the student must set the correct force values so that it goes to
         * a designated area on play */
        public static readonly Exercise EXERCISE_FORCES;
        
        static Exercices() {
            // create forces exercise
            var paramCubeOrigin = new ParamVector3(Vector3.one);
            var paramCubeDimensions = new ParamFloat(1);
            var paramForce1Target = new ParamVector3("Target of Force vector 1", Vector3.up);
            var paramForce2Target = new ParamVector3("Target of Force vector 2", Vector3.up);
            var paramForce3Target = new ParamVector3("Target of Force vector 3", Vector3.up);

            var elemCube = new ElementCuboid("Cube", paramCubeOrigin, paramCubeDimensions, paramCubeDimensions,
                paramCubeDimensions);
            var elemForce1 = new ElementVector("Force vector 1", paramCubeOrigin, paramForce1Target);
            var elemForce2 = new ElementVector("Force vector 2", paramCubeOrigin, paramForce2Target);
            var elemForce3 = new ElementVector("Force vector 3", paramCubeOrigin, paramForce3Target);
            
            EXERCISE_FORCES = new Exercise(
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
                validate: () => {
                    throw new NotImplementedException();
                }
            );
        }
    }
}