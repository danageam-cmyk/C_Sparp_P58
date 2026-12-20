using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Stack<T>
    {
        private List<T> stack = [];

        public int Count { get => stack.Count; }

        public void Push(T element) { stack.Add(element); }

        public T? Pop()
        {
            if (Count == 0) throw new InvalidOperationException("Poping empty stack");
            T last = stack.Last();
            stack.Remove(last);
            return last;
        }
        public T Peek() => stack.Last();
    }
 
    internal class Queue<T>
        {
            private List<T> queue = [];

            public int Count { get => queue.Count; }

            public void Enqueue(T element) { queue.Add(element); }

            public T? Dequeue()
            {
                if (Count == 0) throw new InvalidOperationException("Dequeuing empty queue");
                T first = queue.First();
                queue.Remove(first);
                return first;
            }

            public T Peek() => queue.First();
        }
    }




