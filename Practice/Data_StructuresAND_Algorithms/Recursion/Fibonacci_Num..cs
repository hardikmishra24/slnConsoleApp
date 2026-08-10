using ConsoleApp1.CSharp_Basics.SOLID_Principles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Data_StructuresAND_Algorithms.Recursion
{
    internal class Fibonacci_Num
    {
        public static void Run()
        {
            Console.WriteLine(fibo(5));
        }

        static int fibo(int n)
        {
            // Base condition 
            if(n < 2)
            {
                return n;
            }


            return fibo(n - 1) + fibo(n - 2);  // This is not a tail recussion 
           // It is not tail recursion because after fibo(n - 1) returns, the function still has to calculate fibo(n - 2) and add the two results. In tail recursion, the recursive call must be the final operation with no work left afterward.
        }
    }
}
