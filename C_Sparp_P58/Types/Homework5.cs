using System;
using System.Collections.Generic;
using System.Globalization;

namespace C_Sharp_P58.Types
{
    internal class Homework5
    {
        public void Start()
        {
            Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
            //Task6();
        }

        #region Завдання 1

        private void Task1()
        {
            Models.Magazine m1 = new("Наука і життя", 1920, "Науково-популярний журнал", "+380441234567", "info@nauka.ua", 50);
            Models.Magazine m2 = new("Країна", 2008, "Суспільно-політичний журнал", "+380442345678", "info@krayina.ua", 30);

            m1.Show();
            Console.WriteLine();
            m2.Show();
            Console.WriteLine();

            Console.WriteLine($"m1 == m2: {m1 == m2}");
            Console.WriteLine($"m1 != m2: {m1 != m2}");
            Console.WriteLine($"m1 > m2: {m1 > m2}");
            Console.WriteLine($"m1 < m2: {m1 < m2}");
            Console.WriteLine($"m1.Equals(m2): {m1.Equals(m2)}");

            try
            {
                Console.Write("На скільки змінити кількість співробітників першого журналу: ");
                int count = Convert.ToInt32(Console.ReadLine());

                Models.Magazine bigger = m1 + count;
                Console.WriteLine($"Після збільшення: {bigger.EmployeeCount}");

                Models.Magazine smaller = m1 - count;
                Console.WriteLine($"Після зменшення: {smaller.EmployeeCount}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: некоректне число");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Помилка: занадто велике число");
            }
        }

        #endregion

        #region Завдання 2

        private void Task2()
        {
            Models.Shop s1 = new("Продукти", "вул. Дерибасівська, 1", "Продукти харчування", "+380487654321", "shop1@example.com", 120.5);
            Models.Shop s2 = new("Книгарня", "вул. Преображенська, 5", "Книги та канцтовари", "+380481112233", "shop2@example.com", 80);

            s1.Show();
            Console.WriteLine();
            s2.Show();
            Console.WriteLine();

            Console.WriteLine($"s1 == s2: {s1 == s2}");
            Console.WriteLine($"s1 != s2: {s1 != s2}");
            Console.WriteLine($"s1 > s2: {s1 > s2}");
            Console.WriteLine($"s1 < s2: {s1 < s2}");
            Console.WriteLine($"s1.Equals(s2): {s1.Equals(s2)}");

            try
            {
                Console.Write("На яку площу змінити перший магазин: ");
                double area = ReadDouble();

                Models.Shop bigger = s1 + area;
                Console.WriteLine($"Після збільшення: {bigger.Area}");

                Models.Shop smaller = s1 - area;
                Console.WriteLine($"Після зменшення: {smaller.Area}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: некоректне число");
            }
        }

        #endregion

        #region Завдання 3

        private void Task3()
        {
            Models.ReadingList list = new();
            list += "Кобзар";
            list += "Лісова пісня";

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - додати книгу");
                Console.WriteLine("2 - видалити книгу");
                Console.WriteLine("3 - перевірити, чи є книга у списку");
                Console.WriteLine("4 - показати список");
                Console.WriteLine("5 - замінити книгу за номером");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                try
                {
                    int choice = Convert.ToInt32(Console.ReadLine());
                    if (choice == 0)
                    {
                        break;
                    }

                    if (choice == 1)
                    {
                        Console.Write("Назва книги: ");
                        string title = Console.ReadLine() ?? "";
                        list += title;
                        Console.WriteLine("Книгу додано");
                    }
                    else if (choice == 2)
                    {
                        Console.Write("Назва книги: ");
                        string title = Console.ReadLine() ?? "";
                        list -= title;
                        Console.WriteLine("Книгу видалено");
                    }
                    else if (choice == 3)
                    {
                        Console.Write("Назва книги: ");
                        string title = Console.ReadLine() ?? "";
                        Console.WriteLine(list[title] ? "Є у списку" : "Немає у списку");
                    }
                    else if (choice == 4)
                    {
                        list.Show();
                    }
                    else if (choice == 5)
                    {
                        Console.Write("Номер книги: ");
                        int number = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine($"Зараз там: {list[number - 1]}");
                        Console.Write("Нова назва: ");
                        list[number - 1] = Console.ReadLine() ?? "";
                        Console.WriteLine("Книгу замінено");
                    }
                    else
                    {
                        Console.WriteLine("Невірний вибір");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: некоректне число");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Помилка: занадто велике число");
                }
            }
        }

        #endregion

        #region Завдання 4

        private void Task4()
        {
            string[] days = { "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота", "Неділя" };
            Models.TemperatureArray week = new();

            try
            {
                for (int i = 0; i < 7; i++)
                {
                    Console.Write($"{days[i]}: ");
                    week[i] = ReadDouble();
                }

                Console.WriteLine();
                for (int i = 0; i < 7; i++)
                {
                    Console.WriteLine($"{days[i]}: {week[i]}");
                }
                Console.WriteLine($"Середня температура за тиждень: {week.GetAverage():F1}");

                Console.Write("Номер дня для зміни (0 - понеділок, 6 - неділя): ");
                int day = Convert.ToInt32(Console.ReadLine());
                Console.Write("Нова температура: ");
                week[day] = ReadDouble();
                Console.WriteLine($"Середня температура за тиждень: {week.GetAverage():F1}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: некоректне число");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Помилка: занадто велике число");
            }
        }

        #endregion

        #region Завдання 5

        private void Task5()
        {
            try
            {
                Models.Fraction a = ReadFraction("Перший дріб");
                Models.Fraction b = ReadFraction("Другий дріб");

                Console.WriteLine($"{a} + {b} = {a + b}");
                Console.WriteLine($"{a} - {b} = {a - b}");
                Console.WriteLine($"{a} * {b} = {a * b}");
                Console.WriteLine($"{a} == {b}: {a == b}");
                Console.WriteLine($"{a} != {b}: {a != b}");

                Models.Fraction reduced = new(a.Numerator, a.Denominator);
                reduced.Reduce();
                Console.WriteLine($"Перший дріб у скороченому вигляді: {reduced}");

                Console.WriteLine($"{a} / {b} = {a / b}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: некоректне число");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Помилка: занадто велике число");
            }
        }

        private Models.Fraction ReadFraction(string title)
        {
            Console.WriteLine($"{title}:");
            Console.Write("Чисельник: ");
            long numerator = Convert.ToInt64(Console.ReadLine());
            Console.Write("Знаменник: ");
            long denominator = Convert.ToInt64(Console.ReadLine());
            return new Models.Fraction(numerator, denominator);
        }

        #endregion

        #region Завдання 6

        private void Task6()
        {
            Models.Product p1 = new("Яблука", 50, 12.5m);
            Models.Product p2 = new("Груші", 30, 12.5m);

            p1.Show();
            p2.Show();
            Console.WriteLine();

            Console.WriteLine($"p1 == p2 (за ціною): {p1 == p2}");
            Console.WriteLine($"p1 != p2 (за ціною): {p1 != p2}");
            Console.WriteLine($"p1 > p2 (за кількістю): {p1 > p2}");
            Console.WriteLine($"p1 < p2 (за кількістю): {p1 < p2}");

            try
            {
                Console.Write("На скільки змінити кількість першого товару: ");
                int count = Convert.ToInt32(Console.ReadLine());

                Models.Product more = p1 + count;
                Console.Write("Після збільшення: ");
                more.Show();

                Models.Product less = p1 - count;
                Console.Write("Після зменшення: ");
                less.Show();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: некоректне число");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Помилка: занадто велике число");
            }
        }

        #endregion

        #region Допоміжні методи

        private double ReadDouble()
        {
            string text = (Console.ReadLine() ?? "0").Replace(',', '.');
            return double.Parse(text, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}

#region Простір імен Models

namespace Models
{
    #region Клас Magazine

    internal class Magazine
    {
        private string name = "";
        private int year;
        private int employeeCount;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назва журналу не може бути порожньою");
                }
                name = value.Trim();
            }
        }

        public int Year
        {
            get => year;
            set
            {
                if (value <= 0 || value > DateTime.Today.Year)
                {
                    throw new ArgumentException("Некоректний рік заснування");
                }
                year = value;
            }
        }

        public string Description { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";

        public int EmployeeCount
        {
            get => employeeCount;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Кількість співробітників не може бути від'ємною");
                }
                employeeCount = value;
            }
        }

        public Magazine(string name, int year, string description, string phone, string email, int employeeCount)
        {
            Name = name;
            Year = year;
            Description = description;
            Phone = phone;
            Email = email;
            EmployeeCount = employeeCount;
        }

        public static Magazine operator +(Magazine magazine, int count)
        {
            return new Magazine(magazine.Name, magazine.Year, magazine.Description, magazine.Phone, magazine.Email, magazine.EmployeeCount + count);
        }

        public static Magazine operator -(Magazine magazine, int count)
        {
            return new Magazine(magazine.Name, magazine.Year, magazine.Description, magazine.Phone, magazine.Email, magazine.EmployeeCount - count);
        }

        public static bool operator ==(Magazine? a, Magazine? b)
        {
            if (a is null || b is null)
            {
                return a is null && b is null;
            }
            return a.EmployeeCount == b.EmployeeCount;
        }

        public static bool operator !=(Magazine? a, Magazine? b)
        {
            return !(a == b);
        }

        public static bool operator <(Magazine a, Magazine b)
        {
            return a.EmployeeCount < b.EmployeeCount;
        }

        public static bool operator >(Magazine a, Magazine b)
        {
            return a.EmployeeCount > b.EmployeeCount;
        }

        public override bool Equals(object? obj)
        {
            return obj is Magazine other && EmployeeCount == other.EmployeeCount;
        }

        public override int GetHashCode()
        {
            return EmployeeCount.GetHashCode();
        }

        public void Show()
        {
            Console.WriteLine($"Журнал: {Name}");
            Console.WriteLine($"Рік заснування: {Year}");
            Console.WriteLine($"Опис: {Description}");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Співробітників: {EmployeeCount}");
        }
    }

    #endregion

    #region Клас Shop

    internal class Shop
    {
        private string name = "";
        private double area;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назва магазину не може бути порожньою");
                }
                name = value.Trim();
            }
        }

        public string Address { get; set; } = "";
        public string Profile { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";

        public double Area
        {
            get => area;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Площа магазину має бути додатною");
                }
                area = value;
            }
        }

        public Shop(string name, string address, string profile, string phone, string email, double area)
        {
            Name = name;
            Address = address;
            Profile = profile;
            Phone = phone;
            Email = email;
            Area = area;
        }

        public static Shop operator +(Shop shop, double value)
        {
            return new Shop(shop.Name, shop.Address, shop.Profile, shop.Phone, shop.Email, shop.Area + value);
        }

        public static Shop operator -(Shop shop, double value)
        {
            return new Shop(shop.Name, shop.Address, shop.Profile, shop.Phone, shop.Email, shop.Area - value);
        }

        public static bool operator ==(Shop? a, Shop? b)
        {
            if (a is null || b is null)
            {
                return a is null && b is null;
            }
            return a.Area == b.Area;
        }

        public static bool operator !=(Shop? a, Shop? b)
        {
            return !(a == b);
        }

        public static bool operator <(Shop a, Shop b)
        {
            return a.Area < b.Area;
        }

        public static bool operator >(Shop a, Shop b)
        {
            return a.Area > b.Area;
        }

        public override bool Equals(object? obj)
        {
            return obj is Shop other && Area == other.Area;
        }

        public override int GetHashCode()
        {
            return Area.GetHashCode();
        }

        public void Show()
        {
            Console.WriteLine($"Магазин: {Name}");
            Console.WriteLine($"Адреса: {Address}");
            Console.WriteLine($"Профіль: {Profile}");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Площа: {Area}");
        }
    }

    #endregion

    #region Клас ReadingList

    internal class ReadingList
    {
        private List<string> books = new();
        private string name = "Мій список";

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назва списку не може бути порожньою");
                }
                name = value.Trim();
            }
        }

        public int Count
        {
            get => books.Count;
        }

        public ReadingList()
        {
        }

        public ReadingList(ReadingList other)
        {
            name = other.name;
            books = new List<string>(other.books);
        }

        public string this[int index]
        {
            get
            {
                CheckIndex(index);
                return books[index];
            }
            set
            {
                CheckIndex(index);
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назва книги не може бути порожньою");
                }
                books[index] = value.Trim();
            }
        }

        public bool this[string title]
        {
            get => Contains(title);
        }

        public static ReadingList operator +(ReadingList list, string title)
        {
            ReadingList result = new(list);
            result.Add(title);
            return result;
        }

        public static ReadingList operator -(ReadingList list, string title)
        {
            ReadingList result = new(list);
            result.Remove(title);
            return result;
        }

        public void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Назва книги не може бути порожньою");
            }
            if (Contains(title))
            {
                throw new InvalidOperationException("Ця книга вже є у списку");
            }
            books.Add(title.Trim());
        }

        public void Remove(string title)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].ToLower() == title.Trim().ToLower())
                {
                    books.RemoveAt(i);
                    return;
                }
            }
            throw new InvalidOperationException("Такої книги немає у списку");
        }

        public bool Contains(string title)
        {
            foreach (string book in books)
            {
                if (book.ToLower() == title.Trim().ToLower())
                {
                    return true;
                }
            }
            return false;
        }

        public void Show()
        {
            Console.WriteLine($"{Name} (книг: {Count}):");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= books.Count)
            {
                throw new ArgumentException("Книги з таким номером немає");
            }
        }
    }

    #endregion

    #region Клас TemperatureArray

    internal class TemperatureArray
    {
        public double Monday { get; set; }
        public double Tuesday { get; set; }
        public double Wednesday { get; set; }
        public double Thursday { get; set; }
        public double Friday { get; set; }
        public double Saturday { get; set; }
        public double Sunday { get; set; }

        public double this[int day]
        {
            get
            {
                switch (day)
                {
                    case 0: return Monday;
                    case 1: return Tuesday;
                    case 2: return Wednesday;
                    case 3: return Thursday;
                    case 4: return Friday;
                    case 5: return Saturday;
                    case 6: return Sunday;
                    default: throw new ArgumentException("День тижня має бути від 0 (понеділок) до 6 (неділя)");
                }
            }
            set
            {
                switch (day)
                {
                    case 0: Monday = value; break;
                    case 1: Tuesday = value; break;
                    case 2: Wednesday = value; break;
                    case 3: Thursday = value; break;
                    case 4: Friday = value; break;
                    case 5: Saturday = value; break;
                    case 6: Sunday = value; break;
                    default: throw new ArgumentException("День тижня має бути від 0 (понеділок) до 6 (неділя)");
                }
            }
        }

        public double GetAverage()
        {
            return (Monday + Tuesday + Wednesday + Thursday + Friday + Saturday + Sunday) / 7;
        }
    }

    #endregion

    #region Клас Fraction

    internal class Fraction
    {
        private long denominator = 1;

        public long Numerator { get; set; }

        public long Denominator
        {
            get => denominator;
            set
            {
                if (value == 0)
                {
                    throw new ArgumentException("Знаменник не може дорівнювати нулю");
                }
                denominator = value;
            }
        }

        public Fraction(long numerator, long denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public void Reduce()
        {
            long gcd = Gcd(Numerator, Denominator);
            Numerator /= gcd;
            Denominator /= gcd;
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            return Create(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            return Create(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return Create(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
            {
                throw new DivideByZeroException("Ділення на дріб з нульовим чисельником");
            }
            return Create(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        }

        public static bool operator ==(Fraction? a, Fraction? b)
        {
            if (a is null || b is null)
            {
                return a is null && b is null;
            }
            return a.Numerator * b.Denominator == b.Numerator * a.Denominator;
        }

        public static bool operator !=(Fraction? a, Fraction? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            return obj is Fraction other && this == other;
        }

        public override int GetHashCode()
        {
            long gcd = Gcd(Numerator, Denominator);
            long sign = Denominator < 0 ? -1 : 1;
            return HashCode.Combine(sign * Numerator / gcd, sign * Denominator / gcd);
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        private static Fraction Create(long numerator, long denominator)
        {
            Fraction result = new(numerator, denominator);
            result.Reduce();
            return result;
        }

        private static long Gcd(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                long rest = a % b;
                a = b;
                b = rest;
            }
            return a;
        }
    }

    #endregion

    #region Клас Product

    internal class Product
    {
        private string name = "";
        private int quantity;
        private decimal price;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назва товару не може бути порожньою");
                }
                name = value.Trim();
            }
        }

        public int Quantity
        {
            get => quantity;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Кількість товару не може бути від'ємною");
                }
                quantity = value;
            }
        }

        public decimal Price
        {
            get => price;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Ціна товару не може бути від'ємною");
                }
                price = value;
            }
        }

        public Product(string name, int quantity, decimal price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public static Product operator +(Product product, int count)
        {
            return new Product(product.Name, product.Quantity + count, product.Price);
        }

        public static Product operator -(Product product, int count)
        {
            return new Product(product.Name, product.Quantity - count, product.Price);
        }

        public static bool operator ==(Product? a, Product? b)
        {
            if (a is null || b is null)
            {
                return a is null && b is null;
            }
            return a.Price == b.Price;
        }

        public static bool operator !=(Product? a, Product? b)
        {
            return !(a == b);
        }

        public static bool operator <(Product a, Product b)
        {
            return a.Quantity < b.Quantity;
        }

        public static bool operator >(Product a, Product b)
        {
            return a.Quantity > b.Quantity;
        }

        public override bool Equals(object? obj)
        {
            return obj is Product other && Price == other.Price;
        }

        public override int GetHashCode()
        {
            return Price.GetHashCode();
        }

        public void Show()
        {
            Console.WriteLine($"{Name}: кількість {Quantity}, ціна {Price}");
        }
    }

    #endregion
}

#endregion