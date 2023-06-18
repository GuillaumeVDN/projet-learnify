using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Utils {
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
            } else if ((ch >= '0' && ch <= '9') || ch is ',' or '.') {  // numbers
                while ((ch >= '0' && ch <= '9') || ch is ',' or '.')
                    NextChar();
                x = double.Parse(str.Substring(startPos, this.pos - startPos));
            } else if (ch >= 'a' && ch <= 'z') {  // functions
                while (ch >= 'a' && ch <= 'z')
                    NextChar();
                string func = str.Substring(startPos, this.pos - startPos);
                x = ParseFactor();
                if (func == "sqrt") x = Math.Sqrt(x);
                else if (func == "sin") x = Math.Sin(x);
                else if (func == "cos") x = Math.Cos(x);
                else if (func == "tan") x = Math.Tan(x);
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
            if (Eat('^')) {
                var fact = ParseFactor();
                Debug.Log("fact: " + fact + " x: " + x + " x^fact: " + Math.Pow(x, fact));
                x = Math.Pow(x, fact); // exponentiation
            }
            return x;
        }

        private double DegToRad(double degrees) {
            return degrees * (Math.PI / 180);
        }
    }
}

