using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Arrays
    {
        public void Run()
        {
            Console.WriteLine("Мвсиви ,багатомірні масиви, цикли");
            int[] arr1 = new int[10];
            int[] arr2 = {1, 2, 3 };
            int[] arr3 = [1, 2, 3 ];
            foreach (int X in arr1)
            {
                Console.Write(X + " ");
            }
            Console.WriteLine();
            for (int i = 0; i < arr2.Length; i++)
            {
                Console.Write(arr2[i] + " ");
            }
            Console.WriteLine();

            int[,] arr2d1 = new int[3, 4] { 
                { 1, 2, 3, 4 },
                { 2, 3, 4, 5 },
                { 3, 4, 5, 6 }
            };
            int[,,] arr3d =
            {
                { {1,2}, {3,4}, {5,6},  },
                { {2,3}, {3,4}, {5,6},  },
                { {3,4}, {3,4}, {5,6},  },

            };
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(arr2d1[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("====================");
            int[][] jarr = new int[4][];
            jarr[0] = new int[2] { 1, 2 };
            jarr[1] = new int[4] { 1, 2, 3, 4 };
            jarr[2] = new int[3] { 1, 2, 3 };
            jarr[3] = new int[5] { 1, 2, 3, 4 ,5 };
            foreach (int[] a in jarr)
            {
                foreach (int x in a )
                {
                    Console.Write(x + " ");
                }
                Console.WriteLine();
            }
            Random rdn1 = new Random();
            Random rdn2 = new();
            var rdn3 = new Random();

            Console.WriteLine(rdn1.Next(0, 100) );

        }

    }
}
