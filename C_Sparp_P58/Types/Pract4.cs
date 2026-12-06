using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract4
    {
        public void Run()
        {
            Task1();


        }
        private void Task1()
        {
            Worker w = new() { Name = "John Doe", Salary = 20000 };
            Console.WriteLine(w);
            w += 10000;
            Console.WriteLine(w);
            Worker w2 = new() { Name = "John Doe", Salary = 20000 };
            Worker w3 = new() { Name = "Jom Bom", Salary = 20000 };
            if (w == w2) { Console.WriteLine($"{w} == {w2}"); }
            else Console.WriteLine($"{w} != {w2}");

            if (w == w3) { Console.WriteLine($"{w} == {w3}"); }
            else Console.WriteLine($"{w} != {w3}");

            if (w == w3) Console.WriteLine($"{w} == {w3} ");
            else
            {
                if (w < w3) Console.WriteLine($"{w} > {w3}");
                if (w > w3) Console.WriteLine($"{w} < {w3}");
            }


            Worker w4 = new() { Name = "John Doe", Salary = 20000 };


            if (w.Equals(w4)) Console.WriteLine($"{w} & {w4} --  the same ");
            else Console.WriteLine($"{w} & {w4} --  not the same");

            if (w.Equals(w2)) Console.WriteLine($"{w} & {w2} --  the same ");
            else Console.WriteLine($"{w} & {w2} -- not the same");








        }
    }
    internal class Worker
    {
        public String Name { get; set; }

        public double Salary { get; set; }

        public override string ToString() => $"{Name} , ₴{Salary}";

        public void operator +=(double value)
        {
            Salary += value;

        }

        public static bool operator ==(Worker w1, Worker w2) => w1.Salary == w2.Salary;
        public static bool operator !=(Worker w1, Worker w2) => !(w1 ==w2);
        public static bool operator <(Worker w1, Worker w2) => w1.Salary < w2.Salary;
        public static bool operator >(Worker w1, Worker w2) => w1.Salary > w2.Salary;
        public void operator -=(double value)
        {
            Salary -= value;
        }
    }
}
