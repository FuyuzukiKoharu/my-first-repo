using System.Runtime.Serialization.Formatters;
using System;

namespace TryToUseSum
{
    internal class Program
    {
        public static void Main(string[] args)
        {
        Calculator calt=new Calculator();
        int result = calt.Sum(3);
             Console.WriteLine(result);
        }
        }
        
      public class Calculator
    {
   public int Sum(int x)
    {
        if(x == 1)
        {
          return 1;
        }
        else 
        { 
            return x+Sum(x-1);
        }
    } 
    } 
}
