//using System;

//namespace C_Sharp_P58.Types
//{
//    internal class Homework2
//    {
//        public void Start()
//        {
//            Task1();
//            //Task2();
//            //Task3();
//            //Task4();
//            //Task5();
//            //Task6();
//            //Task7();
//        }

//        #region Завдання 1

//        private void Task1()
//        {
//            Console.Write("Довжина сторони: ");
//            int side = Convert.ToInt32(Console.ReadLine());
//            Console.Write("Символ: ");
//            string input = Console.ReadLine() ?? "";
//            char symbol = input.Length > 0 ? input[0] : '*';

//            DrawSquare(side, symbol);
//        }

//        private void DrawSquare(int side, char symbol)
//        {
//            for (int i = 0; i < side; i++)
//            {
//                for (int j = 0; j < side; j++)
//                {
//                    Console.Write(symbol);
//                }
//                Console.WriteLine();
//            }
//        }

//        #endregion

//        #region Завдання 2

//        private void Task2()
//        {
//            Console.Write("Введіть число: ");
//            long number = Convert.ToInt64(Console.ReadLine());

//            Console.WriteLine(IsPalindrome(number) ? "Паліндром" : "Не паліндром");
//        }

//        private bool IsPalindrome(long number)
//        {
//            if (number < 0)
//            {
//                return false;
//            }

//            long original = number;
//            long reversed = 0;
//            while (number > 0)
//            {
//                reversed = reversed * 10 + number % 10;
//                number /= 10;
//            }

//            return reversed == original;
//        }

//        #endregion

//        #region Завдання 3

//        private void Task3()
//        {
//            int[] original = { 1, 2, 6, -1, 88, 7, 6 };
//            int[] filter = { 6, 88, 7 };

//            Console.WriteLine($"Оригінальний масив: {String.Join(' ', original)}");
//            Console.WriteLine($"Масив для фільтрації: {String.Join(' ', filter)}");

//            int[] result = FilterArray(original, filter);
//            Console.WriteLine($"Результат: {String.Join(' ', result)}");
//        }

//        private int[] FilterArray(int[] original, int[] filter)
//        {
//            int count = 0;
//            for (int i = 0; i < original.Length; i++)
//            {
//                if (!Contains(filter, original[i]))
//                {
//                    count++;
//                }
//            }

//            int[] result = new int[count];
//            int index = 0;
//            for (int i = 0; i < original.Length; i++)
//            {
//                if (!Contains(filter, original[i]))
//                {
//                    result[index] = original[i];
//                    index++;
//                }
//            }

//            return result;
//        }

//        private bool Contains(int[] arr, int value)
//        {
//            for (int i = 0; i < arr.Length; i++)
//            {
//                if (arr[i] == value)
//                {
//                    return true;
//                }
//            }
//            return false;
//        }

//        #endregion

//        #region Завдання 4

//        private void Task4()
//        {
//            Website site = new();
//            site.Input();
//            site.Show();

//            Console.Write("Нова назва сайту: ");
//            site.SetName(Console.ReadLine() ?? "");
//            Console.WriteLine($"Назва сайту: {site.GetName()}");
//            Console.WriteLine($"IP-адреса сайту: {site.GetIp()}");
//            site.Show();
//        }

//        #endregion

//        #region Завдання 5

//        private void Task5()
//        {
//            Magazine magazine = new();
//            magazine.Input();
//            magazine.Show();

//            Console.Write("Новий контактний телефон: ");
//            magazine.SetPhone(Console.ReadLine() ?? "");
//            Console.WriteLine($"Назва журналу: {magazine.GetName()}");
//            Console.WriteLine($"Рік заснування: {magazine.GetYear()}");
//            magazine.Show();
//        }

//        #endregion

//        #region Завдання 6

//        private void Task6()
//        {
//            Shop shop = new();
//            shop.Input();
//            shop.Show();

//            Console.Write("Нова адреса магазину: ");
//            shop.SetAddress(Console.ReadLine() ?? "");
//            Console.WriteLine($"Назва магазину: {shop.GetName()}");
//            Console.WriteLine($"Контактний email: {shop.GetEmail()}");
//            shop.Show();
//        }

//        #endregion

//        #region Завдання 7

//        private void Task7()
//        {
//            Reservoir r1 = new(100);
//            Reservoir r2 = new(200, "Сталь");
//            Reservoir r3 = new(300, "Бетон", true);

//            r1.Show();
//            r2.Show();
//            r3.Show();

//            Console.WriteLine("Працюємо з резервуаром 1");
//            while (true)
//            {
//                Console.Write("1 - налити, 2 - спустошити, 3 - показати, 0 - вихід: ");
//                int choice = Convert.ToInt32(Console.ReadLine());
//                if (choice == 0)
//                {
//                    break;
//                }

//                if (choice == 1)
//                {
//                    Console.Write("Скільки налити: ");
//                    int amount = Convert.ToInt32(Console.ReadLine());
//                    try
//                    {
//                        r1.Fill(amount);
//                        Console.WriteLine("Налито");
//                    }
//                    catch (OverflowException ex)
//                    {
//                        Console.WriteLine(ex.Message);
//                    }
//                    catch (ArgumentOutOfRangeException ex)
//                    {
//                        Console.WriteLine(ex.Message);
//                    }
//                }
//                else if (choice == 2)
//                {
//                    r1.Empty();
//                    Console.WriteLine("Резервуар спустошено");
//                }
//                else if (choice == 3)
//                {
//                    r1.Show();
//                }
//                else
//                {
//                    Console.WriteLine("Невірний вибір");
//                }
//            }
//        }

//        #endregion
//    }

//    #region Клас Website

//    internal class Website
//    {
//        private string name = "";
//        private string url = "";
//        private string description = "";
//        private string ip = "";

//        public void Input()
//        {
//            Console.Write("Назва сайту: ");
//            name = Console.ReadLine() ?? "";
//            Console.Write("Шлях до сайту: ");
//            url = Console.ReadLine() ?? "";
//            Console.Write("Опис сайту: ");
//            description = Console.ReadLine() ?? "";
//            Console.Write("IP-адреса сайту: ");
//            ip = Console.ReadLine() ?? "";
//        }

//        public void Show()
//        {
//            Console.WriteLine($"Сайт: {name}");
//            Console.WriteLine($"Шлях: {url}");
//            Console.WriteLine($"Опис: {description}");
//            Console.WriteLine($"IP-адреса: {ip}");
//        }

//        public string GetName() { return name; }
//        public void SetName(string value) { name = value; }

//        public string GetUrl() { return url; }
//        public void SetUrl(string value) { url = value; }

//        public string GetDescription() { return description; }
//        public void SetDescription(string value) { description = value; }

//        public string GetIp() { return ip; }
//        public void SetIp(string value) { ip = value; }
//    }

//    #endregion

//    #region Клас Magazine

//    internal class Magazine
//    {
//        private string name = "";
//        private int year;
//        private string description = "";
//        private string phone = "";
//        private string email = "";

//        public void Input()
//        {
//            Console.Write("Назва журналу: ");
//            name = Console.ReadLine() ?? "";
//            Console.Write("Рік заснування: ");
//            year = Convert.ToInt32(Console.ReadLine());
//            Console.Write("Опис журналу: ");
//            description = Console.ReadLine() ?? "";
//            Console.Write("Контактний телефон: ");
//            phone = Console.ReadLine() ?? "";
//            Console.Write("Контактний email: ");
//            email = Console.ReadLine() ?? "";
//        }

//        public void Show()
//        {
//            Console.WriteLine($"Журнал: {name}");
//            Console.WriteLine($"Рік заснування: {year}");
//            Console.WriteLine($"Опис: {description}");
//            Console.WriteLine($"Телефон: {phone}");
//            Console.WriteLine($"Email: {email}");
//        }

//        public string GetName() { return name; }
//        public void SetName(string value) { name = value; }

//        public int GetYear() { return year; }
//        public void SetYear(int value) { year = value; }

//        public string GetDescription() { return description; }
//        public void SetDescription(string value) { description = value; }

//        public string GetPhone() { return phone; }
//        public void SetPhone(string value) { phone = value; }

//        public string GetEmail() { return email; }
//        public void SetEmail(string value) { email = value; }
//    }

//    #endregion

//    #region Клас Shop

//    internal class Shop
//    {
//        private string name = "";
//        private string address = "";
//        private string profile = "";
//        private string phone = "";
//        private string email = "";

//        public void Input()
//        {
//            Console.Write("Назва магазину: ");
//            name = Console.ReadLine() ?? "";
//            Console.Write("Адреса: ");
//            address = Console.ReadLine() ?? "";
//            Console.Write("Опис профілю магазину: ");
//            profile = Console.ReadLine() ?? "";
//            Console.Write("Контактний телефон: ");
//            phone = Console.ReadLine() ?? "";
//            Console.Write("Контактний email: ");
//            email = Console.ReadLine() ?? "";
//        }

//        public void Show()
//        {
//            Console.WriteLine($"Магазин: {name}");
//            Console.WriteLine($"Адреса: {address}");
//            Console.WriteLine($"Профіль: {profile}");
//            Console.WriteLine($"Телефон: {phone}");
//            Console.WriteLine($"Email: {email}");
//        }

//        public string GetName() { return name; }
//        public void SetName(string value) { name = value; }

//        public string GetAddress() { return address; }
//        public void SetAddress(string value) { address = value; }

//        public string GetProfile() { return profile; }
//        public void SetProfile(string value) { profile = value; }

//        public string GetPhone() { return phone; }
//        public void SetPhone(string value) { phone = value; }

//        public string GetEmail() { return email; }
//        public void SetEmail(string value) { email = value; }
//    }

//    #endregion

//    #region Клас Reservoir

//    internal class Reservoir
//    {
//        private int volume;
//        private string material;
//        private int current;

//        public Reservoir(int volume) : this(volume, "Невідомо", false)
//        {
//        }

//        public Reservoir(int volume, string material) : this(volume, material, false)
//        {
//        }

//        public Reservoir(int volume, string material, bool isFull)
//        {
//            if (volume <= 0)
//            {
//                throw new ArgumentOutOfRangeException(nameof(volume), "Об'єм має бути додатним");
//            }
//            this.volume = volume;
//            this.material = material;
//            current = isFull ? volume : 0;
//        }

//        public void Fill(int amount)
//        {
//            if (amount <= 0)
//            {
//                throw new ArgumentOutOfRangeException(nameof(amount), "Кількість має бути додатною");
//            }
//            if (current + amount > volume)
//            {
//                throw new OverflowException($"Переповнення: вільного місця лише {volume - current}");
//            }
//            current += amount;
//        }

//        public void Empty()
//        {
//            current = 0;
//        }

//        public void Show()
//        {
//            string state = current == 0 ? "порожній" : current == volume ? "заповнений" : "частково заповнений";
//            Console.WriteLine($"Резервуар: об'єм {volume}, матеріал {material}, налито {current}, стан: {state}");
//        }
//    }

//    #endregion
//}