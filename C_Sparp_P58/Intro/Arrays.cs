using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Arrays
    {

        // ЗАВДАННЯ 1
        private void Task1()
        {
            int[] A = new int[5];
            double[,] B = new double[3, 4];

            Random rnd = new Random();

            Console.WriteLine("Введіть 5 чисел для масиву A:");

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"A[{i}] = ");
                A[i] = int.Parse(Console.ReadLine()!);
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    B[i, j] = Math.Round(
                        rnd.NextDouble() * 100 - 50, 2);
                }
            }

            Console.WriteLine("\nМасив A:");

            foreach (int x in A)
                Console.Write(x + " ");

            Console.WriteLine("\n\nМасив B:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                    Console.Write($"{B[i, j],8:F2}");

                Console.WriteLine();
            }

            double max = double.MinValue;
            double min = double.MaxValue;
            double sum = 0;
            double product = 1;
            double evenSum = 0;
            double oddColumnsSum = 0;

            foreach (int x in A)
            {
                max = Math.Max(max, x);
                min = Math.Min(min, x);
                sum += x;
                product *= x;

                if (x % 2 == 0)
                    evenSum += x;
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    double x = B[i, j];

                    max = Math.Max(max, x);
                    min = Math.Min(min, x);
                    sum += x;
                    product *= x;

                    if (j % 2 == 0)
                        oddColumnsSum += x;
                }
            }

            Console.WriteLine("\nМаксимум: " + max);
            Console.WriteLine("Мінімум: " + min);
            Console.WriteLine("Загальна сума: " + sum);
            Console.WriteLine("Загальний добуток: " + product);
            Console.WriteLine("Сума парних елементів A: " + evenSum);
            Console.WriteLine("Сума непарних стовпців B: " + oddColumnsSum);
        }

        // ЗАВДАННЯ 2
        private void Task2()
        {
            int[,] matrix = new int[5, 5];
            int[] values = new int[25];

            Random rnd = new Random();

            int min = int.MaxValue;
            int max = int.MinValue;

            int minIndex = 0;
            int maxIndex = 0;
            int index = 0;

            Console.WriteLine("\nМатриця 5x5:");

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matrix[i, j] = rnd.Next(-100, 101);
                    values[index] = matrix[i, j];

                    if (values[index] < min)
                    {
                        min = values[index];
                        minIndex = index;
                    }

                    if (values[index] > max)
                    {
                        max = values[index];
                        maxIndex = index;
                    }

                    index++;

                    Console.Write($"{matrix[i, j],5}");
                }

                Console.WriteLine();
            }

            int start = Math.Min(minIndex, maxIndex) + 1;
            int end = Math.Max(minIndex, maxIndex);

            int result = 0;

            for (int i = start; i < end; i++)
                result += values[i];

            Console.WriteLine("\nМінімум: " + min);
            Console.WriteLine("Максимум: " + max);
            Console.WriteLine("Сума між ними: " + result);
        }

        // ЗАВДАННЯ 4
        private void Task4()
        {
            Console.Write("Кількість рядків матриці A: ");
            int rows = int.Parse(Console.ReadLine()!);

            Console.Write("Кількість стовпців матриці A: ");
            int cols = int.Parse(Console.ReadLine()!);

            double[,] A = new double[rows, cols];

            Console.WriteLine("Введіть матрицю A:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = double.Parse(Console.ReadLine()!);
                }
            }

            Console.WriteLine("\n1 - Множення на число");
            Console.WriteLine("2 - Додавання матриць");
            Console.WriteLine("3 - Добуток матриць");

            Console.Write("Оберіть операцію: ");
            int choice = int.Parse(Console.ReadLine()!);

            if (choice == 1)
            {
                Console.Write("Введіть число: ");
                double number = double.Parse(Console.ReadLine()!);

                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        A[i, j] *= number;

                PrintMatrix(A);
            }
            else if (choice == 2)
            {
                Console.Write("Рядки матриці B: ");
                int r = int.Parse(Console.ReadLine()!);

                Console.Write("Стовпці матриці B: ");
                int c = int.Parse(Console.ReadLine()!);

                if (rows != r || cols != c)
                {
                    Console.WriteLine("Матриці мають бути однакового розміру!");
                    return;
                }

                double[,] B = ReadMatrix(r, c);

                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        A[i, j] += B[i, j];

                PrintMatrix(A);
            }
            else if (choice == 3)
            {
                Console.Write("Рядки матриці B: ");
                int r = int.Parse(Console.ReadLine()!);

                Console.Write("Стовпці матриці B: ");
                int c = int.Parse(Console.ReadLine()!);

                if (cols != r)
                {
                    Console.WriteLine("Кількість стовпців A повинна дорівнювати кількості рядків B!");
                    return;
                }

                double[,] B = ReadMatrix(r, c);
                double[,] result = new double[rows, c];

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        for (int k = 0; k < cols; k++)
                        {
                            result[i, j] += A[i, k] * B[k, j];
                        }
                    }
                }

                PrintMatrix(result);
            }
            else
            {
                Console.WriteLine("Невірна операція!");
            }
        }

        private double[,] ReadMatrix(int rows, int cols)
        {
            double[,] matrix = new double[rows, cols];

            Console.WriteLine("Введіть матрицю B:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    matrix[i, j] = double.Parse(Console.ReadLine()!);
                }
            }

            return matrix;
        }

        private void PrintMatrix(double[,] matrix)
        {
            Console.WriteLine("\nРезультат:");

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                    Console.Write($"{matrix[i, j],8:F2}");

                Console.WriteLine();
            }
        }
    }
}


//public void Run()
//        {
//            Console.WriteLine("Мвсиви ,багатомірні масиви, цикли");
//            int[] arr1 = new int[10];
//            int[] arr2 = {1, 2, 3 };
//            int[] arr3 = [1, 2, 3 ];
//            foreach (int X in arr1)
//            {
//                Console.Write(X + " ");
//            }
//            Console.WriteLine();
//            for (int i = 0; i < arr2.Length; i++)
//            {
//                Console.Write(arr2[i] + " ");
//            }
//            Console.WriteLine();

//            int[,] arr2d1 = new int[3, 4] { 
//                { 1, 2, 3, 4 },
//                { 2, 3, 4, 5 },
//                { 3, 4, 5, 6 }
//            };
//            int[,,] arr3d =
//            {
//                { {1,2}, {3,4}, {5,6},  },
//                { {2,3}, {3,4}, {5,6},  },
//                { {3,4}, {3,4}, {5,6},  },

//            };
//            for (int i = 0; i < 3; i++)
//            {
//                for (int j = 0; j < 4; j++)
//                {
//                    Console.Write(arr2d1[i, j] + " ");
//                }
//                Console.WriteLine();
//            }
//            Console.WriteLine("====================");
//            int[][] jarr = new int[4][];
//            jarr[0] = new int[2] { 1, 2 };
//            jarr[1] = new int[4] { 1, 2, 3, 4 };
//            jarr[2] = new int[3] { 1, 2, 3 };
//            jarr[3] = new int[5] { 1, 2, 3, 4 ,5 };
//            foreach (int[] a in jarr)
//            {
//                foreach (int x in a )
//                {
//                    Console.Write(x + " ");
//                }
//                Console.WriteLine();
//            }
//            Random rdn1 = new Random();
//            Random rdn2 = new();
//            var rdn3 = new Random();

//            Console.WriteLine(rdn1.Next(0, 100) );

//        }

//    }
//}
