using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class PractDelegates
    {
        delegate void MessagePrinter(String message);
        public void Run()
        {
            Predicate<int>[] tests = [IsOdd,];
            Console.WriteLine("Введіть число");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Результат перевірок: ");
            foreach (var test in tests)
            {
                Console.WriteLine($"{test.Method.Name}:  {test(number)}");
            }

        }
        private bool IsOdd(int number) => number % 2 == 1;
 
     

        public void Task1()
        {
            MessagePrinter[] printers = [PrintLower, PrintUpper];
            String message = "Hello, World!";
            Console.WriteLine($"Зареєстровано принтерів: {printers.Length}");
            //printers[0].Method.Name()
            Console.WriteLine("Який використати?");
            int choice = Convert.ToInt32(Console.Read() - '0');
            if(choice <= 0 || choice > printers.Length)
            {
                Console.WriteLine("Неправильний вибір");
            }
            else printers[choice - 1](message);
        }

        private void PrintUpper(String message)
        {
            Console.WriteLine(message.ToUpper());
        }

        private void PrintLower(String message)
        {
            Console.WriteLine(message.ToLower());
        }
    }
}
/* https://lb.itstep.org/materials?id_form=14&id_spec=1767&lang=uk
 * Завдання 1
Створіть додаток, що відображає текстове повідомлення. 
Використовуйте механізм делегатів. 
Делегат повинен повертати void і приймати один параметр типу string (текст повідомлення). 
Для тестування додатка створіть різні методи для виклику через делегат.
 */