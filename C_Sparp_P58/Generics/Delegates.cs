using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Delegates
    {
        //     тип повернення
        //        |    назва делегату
        //        |      |      перелік параметрів (без параметрів)
        //        |      |        |
        delegate void EmptyMethod();

        public void Run()
        {
            Console.WriteLine("Делегати");
            // через те, що метод PrintHello відповідає сигнатурі делегата EmptyMethod
            // (повернення - void та без параметрів) він може бути переданий до Execute
            Execute(PrintHello);
            // окрім постійних методів делегатом може бути анонімний метод (лямбда)
            Execute(PrintHello, () => Console.WriteLine("Anonymous method"));
            Console.WriteLine("---------");
            int bestIndex = BestStrategy(
                [1, 2, 3, 4, 5],
                [
                    MeanArithmetic,
                    MeanHarmonic,
                ]
            );
            Console.WriteLine("Шндекс найкращої стратегії -" + bestIndex);

        }
        private void PrintHello()
        {
            Console.WriteLine("Hello");
        }
        //    делегат, як тип даних, дозволяє оперувати з методами, зокрема, робити їх масиви
        //                              |
        private void Execute(params EmptyMethod[] actions)
        {
            foreach (var action in actions)
            {
                action();  // або  action.Invoke();
            }
        }


        delegate double Strategy(int[] data);
        private int BestStrategy(int[] data, params Strategy[] strategies)
        {
            int n = 0;
            double res = strategies[0](data);
            for (int i = 1; i < strategies.Length; i++)
            {
                double r = strategies[i](data);
                if (r > res)
                {
                    res = r;
                    n = i;
                }
            }
            return n;
        }
        private double MeanArithmetic(int[] data) => (double)data.Sum() / data.Length;

        private double MeanHarmonic(int[] data) => data.Length / data.Select(x => 1.0 / x).Sum();
    }
}

/* Делегати
 * Делегати - типізація методів
 * оголошення делегату задає назву типу, який відповідає за сигнатуру методів:
 * які результати повертаються та які параметри приймаються
 */