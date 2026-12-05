using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract3
    {
        public void Run()
        {
            Task2();
        }
        private void Task1()
        {
            Console.Write("How many numbers in series? ");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Odd numbers: ");
            Console.Write(String.Join(' ', Generators.OddNumbers.Generate(n)));
        }
        private void Task2()
        {
            Console.WriteLine("Select figure: ");
            var values = Enum.GetValues(typeof(Figures.Forms));
            foreach (var i in values)
            {
                Console.Write((int)i);
                Console.Write(": ");
                Console.WriteLine(i.ToString());
            }
            int n = Convert.ToInt32(Console.ReadLine()!);
            switch ((Figures.Forms)n)
            {
                case Figures.Forms.Rectangle:
                    new Figures.Rectangle().Draw();
                    break;
                case Figures.Forms.Triangle:
                    break;
                case Figures.Forms.Square:
                    break;
            }
        }
    }
}
namespace C_Sharp_P58.Figures
{
    public enum Forms
    {
        Rectangle,
        Triangle,
        Square
    }
    public class Rectangle
    {
        public void Draw()
        {
            Console.WriteLine("********");
            Console.WriteLine("********");
            Console.WriteLine("********");
        }
    }
}
namespace C_Sharp_P58.Generators
{
    public class OddNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i + 1;
            }
            return res;
        }
    }
    public class EvenNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];

            return res;
        }
    }
    public class FibonacciNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];

            return res;
        }
    }
}
// https://materials.itstep.org/content/350d5557-4608-4621-a890-7427bd60c7bd/uk