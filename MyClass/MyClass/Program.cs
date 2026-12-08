using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;

namespace MyClass
{
    internal class Program
    {
        public static void Main(string[] args)
        {
          Calculator c = new Calculator();
         int x=c.Add(1,2);
         Console.WriteLine(x);
          
        }
   }
 class Calculator
        {
        public int Add(int x, int y)
          {
          int result = x + y;
          return result;
          }
        }
}