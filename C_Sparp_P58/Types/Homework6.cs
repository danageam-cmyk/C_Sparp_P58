using System;
using System.Collections.Generic;
using System.Globalization;

namespace C_Sharp_P58.Types
{
    internal class Homework6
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
            Finance.Money money = new(100, 0, "грн");
            Console.Write("Сума: ");
            money.Show();

            money.SetWhole(120);
            money.SetCents(75);
            Console.Write("Після зміни значень: ");
            money.Show();

            Finance.Product product = new("Хліб", new Finance.Money(25, 50, "грн"));
            product.Show();

            try
            {
                Console.Write("На скільки знизити ціну: ");
                decimal amount = ReadDecimal();
                product.ReducePrice(amount);
                Console.WriteLine("Після зниження ціни:");
                product.Show();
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
        }

        #endregion

        #region Завдання 2

        private void Task2()
        {
            Devices.Device[] devices =
            {
                new Devices.Kettle("Електрочайник Philips", 1.7, 2200),
                new Devices.Microwave("Мікрохвильовка Samsung", 800, 23),
                new Devices.Car("Автомобіль Skoda Octavia", 150, 220),
                new Devices.Steamship("Пароплав Одеса", 120, 800)
            };

            foreach (Devices.Device device in devices)
            {
                device.Show();
                device.Desc();
                device.Sound();
                Console.WriteLine();
            }
        }

        #endregion

        #region Завдання 3

        private void Task3()
        {
            Instruments.MusicalInstrument[] instruments =
            {
                new Instruments.Violin("Скрипка", "4/4"),
                new Instruments.Trombone("Тромбон", "тенор"),
                new Instruments.Ukulele("Укулеле", "сопрано"),
                new Instruments.Cello("Віолончель", "4/4")
            };

            foreach (Instruments.MusicalInstrument instrument in instruments)
            {
                instrument.Show();
                instrument.Desc();
                instrument.Sound();
                instrument.History();
                Console.WriteLine();
            }
        }

        #endregion

        #region Завдання 4

        private void Task4()
        {
            Workers.Worker[] workers =
            {
                new Workers.President("Олександр Ковальчук", 5),
                new Workers.Security("Іван Мельник", "головний вхід", "нічна"),
                new Workers.Manager("Олена Шевчук", "відділ продажів", 12),
                new Workers.Engineer("Андрій Бойко", "електрик", 8)
            };

            foreach (Workers.Worker worker in workers)
            {
                worker.Print();
            }
        }

        #endregion

        #region Завдання 5

        private void Task5()
        {
            Courses.Course course = new("Основи C#", 40);
            Courses.OnlineCourse onlineCourse = new("Алгоритми та структури даних", 60, "Coursera");

            Console.WriteLine(course);
            Console.WriteLine(onlineCourse);
        }

        #endregion

        #region Завдання 6

        private void Task6()
        {
            List<Discounts.Product> products = new()
            {
                new Discounts.Electronics("Телевізор", 18000m),
                new Discounts.Electronics("Навушники", 2500m),
                new Discounts.Furniture("Диван", 12000m),
                new Discounts.Furniture("Стілець", 1500m)
            };

            foreach (Discounts.Product product in products)
            {
                decimal discount = product.CalculateDiscount();
                Console.WriteLine($"{product.Name}: ціна {product.Price:F2} грн, знижка {discount:F2} грн, до сплати {product.Price - discount:F2} грн");
            }
        }

        #endregion

        #region Допоміжні методи

        private decimal ReadDecimal()
        {
            string text = (Console.ReadLine() ?? "0").Replace(',', '.');
            return decimal.Parse(text, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}

#region Простір імен Finance

namespace Finance
{
    internal class Money
    {
        private int whole;
        private int cents;
        private string currency = "";

        public Money(int whole, int cents, string currency)
        {
            SetWhole(whole);
            SetCents(cents);
            if (string.IsNullOrWhiteSpace(currency))
            {
                throw new ArgumentException("Не вказано валюту");
            }
            this.currency = currency.Trim();
        }

        public void SetWhole(int value)
        {
            if (value < 0)
            {
                throw new ArgumentException("Ціла частина не може бути від'ємною");
            }
            whole = value;
        }

        public void SetCents(int value)
        {
            if (value < 0 || value > 99)
            {
                throw new ArgumentException("Копійки мають бути від 0 до 99");
            }
            cents = value;
        }

        public int GetWhole()
        {
            return whole;
        }

        public int GetCents()
        {
            return cents;
        }

        public long GetTotalCents()
        {
            return whole * 100L + cents;
        }

        public void Subtract(decimal amount)
        {
            long amountCents = (long)Math.Round(amount * 100);
            if (amountCents < 0)
            {
                throw new ArgumentException("Сума зниження не може бути від'ємною");
            }

            long total = GetTotalCents() - amountCents;
            if (total < 0)
            {
                throw new InvalidOperationException("Сума зниження більша за наявну суму");
            }

            whole = (int)(total / 100);
            cents = (int)(total % 100);
        }

        public override string ToString()
        {
            return $"{whole}.{cents:D2} {currency}";
        }

        public void Show()
        {
            Console.WriteLine(ToString());
        }
    }

    internal class Product
    {
        private string name = "";
        private Money price;

        public Product(string name, Money price)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Не вказано назву товару");
            }
            this.name = name.Trim();
            this.price = price;
        }

        public void ReducePrice(decimal amount)
        {
            price.Subtract(amount);
        }

        public void Show()
        {
            Console.WriteLine($"{name}: {price}");
        }
    }
}

#endregion

#region Простір імен Devices

namespace Devices
{
    internal class Device
    {
        public string Name { get; }

        public Device(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Не вказано назву пристрою");
            }
            Name = name.Trim();
        }

        public virtual void Sound()
        {
            Console.WriteLine("Пристрій видає якийсь звук");
        }

        public void Show()
        {
            Console.WriteLine($"Пристрій: {Name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"{Name} - звичайний пристрій");
        }
    }

    internal class Kettle : Device
    {
        private double volume;
        private int power;

        public Kettle(string name, double volume, int power) : base(name)
        {
            this.volume = volume;
            this.power = power;
        }

        public override void Sound()
        {
            Console.WriteLine("Шшшш... Буль-буль-буль... Клац!");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: електричний чайник, об'єм {volume} л, потужність {power} Вт");
        }
    }

    internal class Microwave : Device
    {
        private int power;
        private int volume;

        public Microwave(string name, int power, int volume) : base(name)
        {
            this.power = power;
            this.volume = volume;
        }

        public override void Sound()
        {
            Console.WriteLine("Жжжжж... Дзинь!");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: мікрохвильова піч, потужність {power} Вт, об'єм камери {volume} л");
        }
    }

    internal class Car : Device
    {
        private int horsePower;
        private int maxSpeed;

        public Car(string name, int horsePower, int maxSpeed) : base(name)
        {
            this.horsePower = horsePower;
            this.maxSpeed = maxSpeed;
        }

        public override void Sound()
        {
            Console.WriteLine("Врум-врум! Бі-бі!");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: легковий автомобіль, {horsePower} к.с., максимальна швидкість {maxSpeed} км/год");
        }
    }

    internal class Steamship : Device
    {
        private int length;
        private int passengers;

        public Steamship(string name, int length, int passengers) : base(name)
        {
            this.length = length;
            this.passengers = passengers;
        }

        public override void Sound()
        {
            Console.WriteLine("У-у-у-у-у! (гудок пароплава)");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: пароплав, довжина {length} м, вміщує {passengers} пасажирів");
        }
    }
}

#endregion

#region Простір імен Instruments

namespace Instruments
{
    internal class MusicalInstrument
    {
        public string Name { get; }

        public MusicalInstrument(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Не вказано назву інструмента");
            }
            Name = name.Trim();
        }

        public virtual void Sound()
        {
            Console.WriteLine("Музичний інструмент видає звук");
        }

        public void Show()
        {
            Console.WriteLine($"Музичний інструмент: {Name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"{Name} - музичний інструмент");
        }

        public virtual void History()
        {
            Console.WriteLine("Історія цього інструмента невідома");
        }
    }

    internal class Violin : MusicalInstrument
    {
        private string size;

        public Violin(string name, string size) : base(name)
        {
            this.size = size;
        }

        public override void Sound()
        {
            Console.WriteLine("Скрипка співає високим ніжним голосом: і-і-і-і");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: смичковий інструмент, 4 струни, розмір {size}");
        }

        public override void History()
        {
            Console.WriteLine("Скрипка з'явилася в Італії на початку XVI століття. Уславилися скрипкові майстри з Кремони: Аматі, Страдіварі, Гварнері.");
        }
    }

    internal class Trombone : MusicalInstrument
    {
        private string kind;

        public Trombone(string name, string kind) : base(name)
        {
            this.kind = kind;
        }

        public override void Sound()
        {
            Console.WriteLine("Тромбон гучно гудить: бу-у-ам, бу-у-ам");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: мідний духовий інструмент з висувною кулісою, різновид - {kind}");
        }

        public override void History()
        {
            Console.WriteLine("Тромбон розвинувся з сакбута в XV столітті. Його назва з італійської означає велика труба.");
        }
    }

    internal class Ukulele : MusicalInstrument
    {
        private string kind;

        public Ukulele(string name, string kind) : base(name)
        {
            this.kind = kind;
        }

        public override void Sound()
        {
            Console.WriteLine("Укулеле дзенькає: дзинь-дзилінь-дзинь");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: невелика гавайська гітара, 4 струни, різновид - {kind}");
        }

        public override void History()
        {
            Console.WriteLine("Укулеле з'явилося на Гаваях наприкінці XIX століття на основі невеликих португальських струнних інструментів, привезених емігрантами.");
        }
    }

    internal class Cello : MusicalInstrument
    {
        private string size;

        public Cello(string name, string size) : base(name)
        {
            this.size = size;
        }

        public override void Sound()
        {
            Console.WriteLine("Віолончель співає низьким оксамитовим голосом: у-у-у-м");
        }

        public override void Desc()
        {
            Console.WriteLine($"{Name}: смичковий інструмент, 4 струни, розмір {size}, під час гри стоїть на підлозі");
        }

        public override void History()
        {
            Console.WriteLine("Віолончель з'явилася в Італії на початку XVI століття, а її сучасну форму закріпили кремонські майстри.");
        }
    }
}

#endregion

#region Простір імен Workers

namespace Workers
{
    internal abstract class Worker
    {
        public string Name { get; }

        protected Worker(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Не вказано ім'я працівника");
            }
            Name = name.Trim();
        }

        public abstract void Print();
    }

    internal class President : Worker
    {
        private int termYears;

        public President(string name, int termYears) : base(name)
        {
            this.termYears = termYears;
        }

        public override void Print()
        {
            Console.WriteLine($"Президент {Name}. Термін повноважень: {termYears} р. Керує всією компанією.");
        }
    }

    internal class Security : Worker
    {
        private string post;
        private string shift;

        public Security(string name, string post, string shift) : base(name)
        {
            this.post = post;
            this.shift = shift;
        }

        public override void Print()
        {
            Console.WriteLine($"Охоронець {Name}. Пост: {post}, зміна: {shift}. Стежить за порядком і безпекою.");
        }
    }

    internal class Manager : Worker
    {
        private string department;
        private int teamSize;

        public Manager(string name, string department, int teamSize) : base(name)
        {
            this.department = department;
            this.teamSize = teamSize;
        }

        public override void Print()
        {
            Console.WriteLine($"Менеджер {Name}. Відділ: {department}, у підпорядкуванні: {teamSize} осіб. Організовує роботу команди.");
        }
    }

    internal class Engineer : Worker
    {
        private string specialization;
        private int experience;

        public Engineer(string name, string specialization, int experience) : base(name)
        {
            this.specialization = specialization;
            this.experience = experience;
        }

        public override void Print()
        {
            Console.WriteLine($"Інженер {Name}. Спеціалізація: {specialization}, стаж: {experience} р. Проєктує та обслуговує обладнання.");
        }
    }
}

#endregion

#region Простір імен Courses

namespace Courses
{
    internal class Course
    {
        public string Name { get; }
        public int Duration { get; }

        public Course(string name, int duration)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Не вказано назву курсу");
            }
            if (duration <= 0)
            {
                throw new ArgumentException("Тривалість курсу має бути додатною");
            }
            Name = name.Trim();
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Курс: {Name}, тривалість: {Duration} год";
        }
    }

    internal class OnlineCourse : Course
    {
        public string Platform { get; }

        public OnlineCourse(string name, int duration, string platform) : base(name, duration)
        {
            if (string.IsNullOrWhiteSpace(platform))
            {
                throw new ArgumentException("Не вказано платформу курсу");
            }
            Platform = platform.Trim();
        }

        public override string ToString()
        {
            return $"{base.ToString()}, платформа: {Platform}";
        }
    }
}

#endregion

#region Простір імен Discounts

namespace Discounts
{
    internal abstract class Product
    {
        public string Name { get; }
        public decimal Price { get; }

        protected Product(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Не вказано назву товару");
            }
            if (price < 0)
            {
                throw new ArgumentException("Ціна не може бути від'ємною");
            }
            Name = name.Trim();
            Price = price;
        }

        public abstract decimal CalculateDiscount();
    }

    internal class Electronics : Product
    {
        public Electronics(string name, decimal price) : base(name, price)
        {
        }

        public override decimal CalculateDiscount()
        {
            if (Price > 10000)
            {
                return Price * 0.15m;
            }
            return Price * 0.10m;
        }
    }

    internal class Furniture : Product
    {
        public Furniture(string name, decimal price) : base(name, price)
        {
        }

        public override decimal CalculateDiscount()
        {
            if (Price > 5000)
            {
                return Price * 0.20m;
            }
            return Price * 0.05m;
        }
    }
}

#endregion