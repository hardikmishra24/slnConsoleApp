using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Data_StructuresAND_Algorithms.Recursion
{
    internal class BinarySearch
    {
        public static void Run()
        {
            int[] arr = { 2, 3, 4, 6, 7, 8, 9, 11 };  
            int target = 8;


            Console.WriteLine(search(arr, target, 0, arr.Length-1));
        }

        static int search(int[] arr, int target ,int s, int e)
        {
            if (s > e)
            {
                return -1;
            }

            int m = e + s / 2;


            if (arr[m] == target)
            {
                return m;
            }

            if(target < arr[m])
            {
                return search(arr, target, s, m - 1);
            }

            return search(arr, target, s + 1, m);
        }
    }
}
