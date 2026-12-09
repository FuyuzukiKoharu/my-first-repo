using System;

namespace Loop_and_Recursion
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Calculator c = new Calculator();
            c.PrintXTo1(3);
        }
    }

    class Calculator
    {
        public void PrintXTo1(int x)
        {
            for (int i = x; i >= 0; i--) 
            {
                Console.WriteLine(i);
            }
        }
    }
}
//         public void PrintXTo1(int x)
//         {
//             if (x == 1)
//             {
//                 Console.WriteLine(x);
//             }
//             else
//             {
//                 Console.WriteLine(x);
//                 PrintXTo1(x - 1);
//             }
//         }
//     }
// }