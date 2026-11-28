using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract1
    {
        public void Start()
        {

            //StartTask1()
            //StartTask2();
            //StartTask3();
            StartTask4();
            City city = new()
            {
                Name = "Niko",
                Contry = "UA",
                Citizens = 500_000,
                Phone = "+380512",
                Districts = ["Central", "Ingul"]
            };


        }


        class City
        {
            public String Name { get; set; } = "The City";
            public String Contry { get; set; } = "The Country";
            public long Citizens { get; set; } = 100_000_000;
            public String Phone { get; set; } = "+380";
            public String[] Districts { get; set; } = ["Tairovo", "Cheremyshkci"];


        }

        int[] SortAsc(int[] arr)
        {
            


            return arr;
        }

        private void StartTask4()
        {


        }



        private void StartTask3() {

            Random rnd = new();
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++)
            {
                arr[i] = rnd.Next(100);
            }
            Console.WriteLine($"Data: {String.Join(',', arr)}");
            Console.WriteLine("+/- to sort ASC/DESC ");
            ConsoleKeyInfo c = Console.ReadKey(true);
            if (c.KeyChar == '+')
            {
                Console.WriteLine("ASC");
            }
            else
            {
                Console.WriteLine("DESC");
            }
        }


        private void StartTask2() {
            Console.Write("Task2 : Enter Number:");
                int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(IsFibonacci(num) ? "Yes" : "No");
        }

        private bool IsFibonacci(int num)
        {

            long a = 1, b = 1;
            do
            {
                if (b == num) return true;
                (a, b) = (b, a + b);
            } while (b < num);
            return false;
        }

        private void StartTask1()
        {
            Console.Write("Task 1: Enter range from: ");
            int rangeFrom = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter range to: ");
            int rangeTo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Product: {Task1(rangeFrom, rangeTo)}");

        }

        //
        private long Task1(int rangeFrom, int rangeTo)
        {
            long res = 1;
            for(int i = rangeFrom; i <=rangeTo; ++i )
            {
                res *= i;
            }
            return res;
        }


    }
}
