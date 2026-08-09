using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.CSharp_Basics.Loops
{
    internal class Nested_For_loop
    {
        public static void Run()
        {
            for(int i = 0; i < 3; i++) // Outer loops runs for once then it runs again when the inner loop is completed.
            {
                Console.WriteLine("Outer loop");
                for(int j = 0; j < 3; j++) // Inner loop runs completely then it is thrown back to outer loop.
                {
                    Console.WriteLine("Inner loop");
                }
            }
            Console.WriteLine("Loops terminated");
        }
    }
}
