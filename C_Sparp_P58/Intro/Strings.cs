using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    /// <summary>
    /// Рядки, робота з рядками 
    /// </summary>
    internal class Strings
    {
        public void Run()
        {
            String str = "";
            Random rdn = new();
            const int N = 10;
            for (int i = 0; i < N; i++)
            {
                str += (char)rdn.Next(24, 127);
            }
            Console.WriteLine(str);
            ///
            StringBuilder sb = new();
            for (int i = 0; i < N; i++)
            {
                sb.Append((char)rdn.Next(32, 127));
            }
            str = sb.ToString();
            Console.WriteLine(str);
            ////
            char[] chars = new char[N];
            for (int i = 0; i < N; i++)
            {
                chars[i] = (char)rdn.Next(32, 127);
            }
            str = new String(chars);
            Console.WriteLine(str);
            Console.WriteLine(chars.ToString());
            Console.WriteLine("============");
            str = "Hello World";
            Console.WriteLine(str[1]);
            Console.WriteLine(str[1..10]);
            Console.WriteLine(str[..10]);
            Console.WriteLine(str[1..]);
            Console.WriteLine(str[..1]);
            ///
            Console.WriteLine($"Випадкове значення  {rdn.Next()} ");
            Console.WriteLine($" {str[..10]}{str[11..]}");
            Console.WriteLine($" {str[10..]}{str[10..]}");
        }

        // ЗАВДАННЯ 3
        private void Task3()
        {
            Console.Write("Введіть текст: ");
            string text = Console.ReadLine() ?? "";

            Console.Write("Введіть ключ зсуву: ");
            int shift = int.Parse(Console.ReadLine()!);

            string encrypted = Caesar(text, shift);

            Console.WriteLine("Зашифрований текст: " + encrypted);

            string decrypted = Caesar(encrypted, -shift);

            Console.WriteLine("Розшифрований текст: " + decrypted);
        }

        private string Caesar(string text, int shift)
        {
            shift = ((shift % 26) + 26) % 26;

            StringBuilder result = new StringBuilder();

            foreach (char c in text)
            {
                if (c >= 'a' && c <= 'z')
                {
                    result.Append(
                        (char)('a' + (c - 'a' + shift) % 26));
                }
                else if (c >= 'A' && c <= 'Z')
                {
                    result.Append(
                        (char)('A' + (c - 'A' + shift) % 26));
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        // ЗАВДАННЯ 5
        private void Task5()
        {
            Console.Write("Введіть арифметичний вираз: ");

            string expression = Console.ReadLine() ?? "";

            try
            {
                string[] parts = expression.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0 || parts.Length % 2 == 0)
                    throw new FormatException();

                double result = double.Parse(parts[0]);

                for (int i = 1; i < parts.Length; i += 2)
                {
                    double number = double.Parse(parts[i + 1]);

                    if (parts[i] == "+")
                        result += number;
                    else if (parts[i] == "-")
                        result -= number;
                    else
                        throw new FormatException();
                }

                Console.WriteLine("Результат: " + result);
            }
            catch
            {
                Console.WriteLine("Помилка у виразі!");
                Console.WriteLine("Приклад: 10 + 5 - 3");
            }
        }

        // ЗАВДАННЯ 6
        private void Task6()
        {
            Console.Write("Введіть текст: ");

            string text = Console.ReadLine() ?? "";

            StringBuilder result = new StringBuilder(text);

            bool upper = true;

            for (int i = 0; i < result.Length; i++)
            {
                if (upper && char.IsLetter(result[i]))
                {
                    result[i] = char.ToUpper(result[i]);
                    upper = false;
                }

                if (result[i] == '.' ||
                    result[i] == '!' ||
                    result[i] == '?')
                {
                    upper = true;
                }
            }

            Console.WriteLine("Результат:");
            Console.WriteLine(result.ToString());
        }

        // ЗАВДАННЯ 7
        private void Task7()
        {
            Console.Write("Введіть текст: ");

            string text = Console.ReadLine() ?? "";

            Console.Write("Введіть неприпустиме слово: ");

            string forbidden = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(forbidden))
            {
                Console.WriteLine("Слово не може бути порожнім!");
                return;
            }

            string[] words = text.Split(' ');

            int count = 0;

            for (int i = 0; i < words.Length; i++)
            {
                string clean = words[i].Trim(
                    ',', '.', '!', '?', ':', ';',
                    '"', '\'', '(', ')');

                if (string.Equals(
                    clean,
                    forbidden,
                    StringComparison.OrdinalIgnoreCase))
                {
                    int start = words[i].IndexOf(
                        clean,
                        StringComparison.OrdinalIgnoreCase);

                    words[i] = words[i].Remove(
                        start,
                        clean.Length).Insert(
                        start,
                        new string('*', clean.Length));

                    count++;
                }
            }

            string result = string.Join(" ", words);

            Console.WriteLine("\nРезультат:");
            Console.WriteLine(result);

            Console.WriteLine(
                $"\nСтатистика: {count} заміни слова {forbidden}.");
        }
    }
}
    }
}

/*
 * 
 * 
 * 
*/