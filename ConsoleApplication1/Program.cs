using System;
using MathLib;

namespace ConsoleApplication1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello World");
            int result = Calculator.Add(1, 2);
            Console.WriteLine(result);
            Console.ReadKey();
        }
    }
}