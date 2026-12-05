using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract2
    {
        public void Start()
        {
            Console.WriteLine("Практика ч.2");
            StartTask1();
            //IntFormString();
        }

        private void StartTask1()
        {
            Console.WriteLine("Enter num and press Enter");
            String? numSrting = Console.ReadLine();
            try
            {

                Task1();

            }
            catch (ArgumentOutOfRangeException ex)                         // блоки catch відповідають 
            {                                                             // за оброблення винятків
                Console.WriteLine(                                        // Блоків може бути багато,
                    $"Eror: {ex.Message}");        // кожен зі своїм типом
            }                                                             // винятків. Спрацьовує
            catch (FormatException ex)
            {
                Console.WriteLine(                                        // Блоків може бути багато,
                   $"Eror: {ex.Message}");
            }
        }
        private void Task1()
        {
            Console.WriteLine("Enter num and press Enter");
            String? numSrting = Console.ReadLine();
            if (numSrting == null)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            if (numSrting.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in numSrting)
            {
                int digin = (int)(c - '0');
                if (digin < 0 || digin > 9)
                {
                    throw new FormatException($"Non-digin symbol '{c}' (code{(int)c} ");
                }
                res = res * 10 + digin;
                if (res < int.MaxValue)
                {
                    throw new OverflowException("Integer  overflow: number too big");
                }
            }
            Console.WriteLine($"Integer value: {res}");
        }


        //private int IntFormString(String numSrting)
        //{
        //    if (numSrting == null)
        //    {
        //        throw new FormatException("Empty string conversion impossible");
        //    }
        //    if (numSrting.Length == 0)
        //    {
        //        throw new FormatException("Empty string conversion impossible");
        //    }
        //    long res = 0;
        //    foreach (char c in numSrting)
        //    {
        //        int digin = (int)(c - '0');
        //        if (digin < 0 || digin > 9)
        //        {
        //            throw new FormatException($"Non-digin symbol '{c}' (code{(int)c} ");
        //        }
        //        res = res * 10 + digin;
        //        if (res < int.MaxValue)
        //        {
        //            throw new OverflowException("Integer  overflow: number too big");
        //        }
        //    }
        //}



    }
}
