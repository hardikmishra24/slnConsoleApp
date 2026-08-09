using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Data_StructuresAND_Algorithms
{
    internal class Time_Complexity
    {
        public static int Count(int[] a)
        {
            int n = a.Length;
            int counter = 0; // It tells how many three groups are there so that the sum is 0. triplets

            for(int i = 0; i < n; i++)
            {
                for(int j = i + 1; j < n; j++)
                {
                    for (int k = j + 1; k < n; k++)
                    {
                        if (a[i] + a[j] + a[k] == 0)
                        {
                            counter++;
                        }
                    }
                }
            }
            return counter;
        }
    }
}
