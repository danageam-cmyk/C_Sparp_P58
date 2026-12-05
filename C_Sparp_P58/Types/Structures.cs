using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Structures
    {
        public void Run()
        {
            Console.WriteLine("Структури");
            PointS a = new() { X = 10, Y = 20 };
            PointS b = a;
            Console.Write(a);
            Console.WriteLine(b);// (10;20)(10;20)
            a.X = 30;
            Console.Write(a);// зміни тільки в а
            Console.WriteLine(b);// (30;20)(10;20)
            //*
            Console.WriteLine("Структури2");
            PointC a2 = new() { X = 10, Y = 20 };
            PointC b2 = a2;
            Console.Write(a2);
            Console.WriteLine(b2); // (10;20)(10;20)
            a2.X = 30;
            Console.Write(a2); // зміни видно як в а так і в b
            Console.WriteLine(b2);// (30;20)(30;20)
            b2.Y = 40;
            Console.Write(a2);
            Console.WriteLine(b2);
        }
    }

    internal struct PointS
    {
        public double X { get; set; }
        public double Y { get; set; }
        public override string ToString()
        {
            return $"({X};{Y})";
        }
    }


    internal class PointC
    {
        public double X { get; set; }
        public double Y { get; set; }
        public override string ToString()
        {
            return $"({X};{Y})";
        }
    }
}


/*Структури це базові типи для Value-об'эктів
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 */