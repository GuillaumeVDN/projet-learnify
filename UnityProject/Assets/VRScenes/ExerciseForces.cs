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

    public static class Test {
        public static double CalculateExpression(string expression) {
            string str = expression.Trim().ToLower();
            return new Calculation(str).Parse();
        }

        public class Calculation {
            private string str;
            private int pos = -1, ch;

            public Calculation(string str) {
                this.str = str;
            }

            private void NextChar() {
                ch = (++pos < str.Length) ? str[pos] : -1;
            }

            private bool Eat(int charToEat) {
                while (ch == ' ')
                    NextChar();
                if (ch == charToEat) {
                    NextChar();
                    return true;
                }
                return false;
            }

            public double Parse() {
                NextChar();
                double x = ParseExpression();
                if (pos < str.Length)
                    throw new Exception("When parsing expression '" + str + "', unexpected character '" + (char) ch + "'");
                return x;
            }

            private double ParseExpression() {
                double x = ParseTerm();
                for (;;) {
                    if (Eat('+'))
                        x += ParseTerm(); // addition
                    else if (Eat('-'))
                        x -= ParseTerm(); // subtraction
                    else
                        return x;
                }
            }

            private double ParseTerm() {
                var x = ParseFactor();
                for (;;) {
                    if (Eat('*'))
                        x *= ParseFactor(); // multiplication
                    else if (Eat('/'))
                        x /= ParseFactor(); // division
                    else
                        return x;
                }
            }

            private double ParseFactor() {
                if (Eat('+'))
                    return ParseFactor(); // unary plus
                if (Eat('-'))
                    return -ParseFactor(); // unary minus
                double x;
                int startPos = this.pos;
                if (Eat('(')) {  // parentheses
                    x = ParseExpression();
                    Eat(')');
                } else if ((ch >= '0' && ch <= '9') || ch == '.') {  // numbers
                    while ((ch >= '0' && ch <= '9') || ch == '.')
                        NextChar();
                    x = double.Parse(str.Substring(startPos, this.pos - startPos));
                } else if (ch >= 'a' && ch <= 'z') {  // functions
                    while (ch >= 'a' && ch <= 'z')
                        NextChar();
                    string func = str.Substring(startPos, this.pos - startPos);
                    x = ParseFactor();
                    if (func == "sqrt") x = Math.Sqrt(x);
                    else if (func == "sin") x = Math.Sin(DegToRad(x));
                    else if (func == "cos") x = Math.Cos(DegToRad(x));
                    else if (func == "tan") x = Math.Tan(DegToRad(x));
                    else if (func == "ln") x = Math.Log(x);
                    else if (func == "log") x = Math.Log10(x);
                    else if (func == "ceil") x = Math.Ceiling(x);
                    else if (func == "floor") x = Math.Floor(x);
                    else if (func == "round") x = Math.Round(x);
                    else if (func == "abs") x = Math.Abs(x);
                    else throw new Exception("When parsing expression '" + str + "', unknown function '" + func + "'");
                } else {
                    throw new Exception("When parsing expression '" + str + "', unexpected character : '" + (char)ch + "'");
                }
                if (Eat('^'))
                    x = Math.Pow(x, ParseFactor()); // exponentiation
                return x;
            }

            private double DegToRad(double degrees) {
                return degrees * (Math.PI / 180);
            }
        }
    }
}