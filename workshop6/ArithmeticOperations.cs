using System;

namespace Workshop6
{
    internal class ArithmeticOperations
    {
        public delegate int Calculate(int a, int b);

        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;
    }
}
