using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace C_Sharp_P58.Generics
{
    internal class Intro
    { 
        public void Run()
        {
            Console.WriteLine("Generic - Узагальнене програмування");
            Type dbl = typeof(double);
            Console.WriteLine(FirstG<int>(10, 20));
            Console.WriteLine(MaxG<int>(2, 12));
            Console.WriteLine(MaxG<string>("2", "12"));
            Console.WriteLine(Max<int>(1, 2, 3, 4, 5));
            Console.WriteLine(Max<int>(2, 3, 4));
            Console.WriteLine(Max<int>([2, 3, 4]));
            Console.WriteLine(Min<int>([2, 3, 4]));
            Console.WriteLine(Sum<int>(1, 2, 3, 4, 5));
            Console.WriteLine(Sum<string>("1", "2", "3", "4", "5"));
            Console.WriteLine("---------------------");
            Stack<int> stack = new();
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            try { while (true) Console.WriteLine(stack.Pop()); }
            catch { Console.WriteLine("--END--"); }
            Queue<int> queue = new();
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            try { while (true) Console.WriteLine(queue.Dequeue()); }
            catch { Console.WriteLine("--- END ---"); }


        }
        public T FirstG<T>(T x, T y) => x;

        public T MaxG<T>(T x, T y) where T : IComparable<T> =>
            x.CompareTo(y) > 0 ? x : y;

        public T Max<T>(params T[] args) where T : IComparable<T>
        {
            T max = args[0];
            foreach (T x in args)
            {
                if (x.CompareTo(max) > 0)
                {
                    max = x;
                }
            }
            return max;
        }
        public T Min<T>(params T[] args) where T : IComparable<T>
        {
            T min = args[1];
            foreach (T x in args)
            {
                if (x.CompareTo(min) < 0)
                {
                    min = x;
                }
            }
            return min;
        }

        public T Sum<T>(params T[] args)
        {
            dynamic s = (dynamic)args[0]!;
            foreach (T x in args.Skip(1))
            {
                s += (dynamic)x!;
            }
            return s;
        }

        

    }
}


//