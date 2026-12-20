using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Oopp
{
    


    internal class Interface
    {
        public void Run()
        {
            IPublication[] publications =
            [
                new Post() { Text = "Hello" },
                new Massage() { Text = "Hi" },
                new Post() { Text = "How are you?" },
                new Massage() { Text = "Fine, thanks!" }
            ];
            foreach (var publication in publications)
            {
                if( publication is IPrintable prn)
                {
                    prn.Print();
                }
                else
                {
                    Console.WriteLine("Publication is not printable");
                }
            }
        }
    }
    interface IPrintable
    {
        void Print();
    }

    interface IPublication
    {
        
    }

    class Massage : IPrintable , IPublication
    {
        public String Text { get; set; } = "";
        public void Print()
        {
            Console.WriteLine(Text);
        }
    }

    class Post : IPublication
    {
        public String Text { get; set; } = "";
        public void Print()
        {
            Console.WriteLine(Text);
        }
    }
}
