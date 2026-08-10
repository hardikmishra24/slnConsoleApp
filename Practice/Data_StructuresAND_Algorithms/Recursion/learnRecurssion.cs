using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Data_StructuresAND_Algorithms.Recursion
{
    internal class learnRecurssion
    {
        public static void Run()
        {
            Print(1);
        }

        static void Print(int n)
        {
            // Base condition
            if(n == 5)
            {
                return; // It returns the Print(5) to the place from where it was called earlier i.e. in this case Print(4). Then the recursion stops
            }

            Console.WriteLine(n);
            Print(n+ 1);  // In the function call Print this is the last statement which runs. This is called tail recurssion.
        }
    }
}
