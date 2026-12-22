using System;

namespace C_Sharp_P58.Types
{
    internal class Homework7
    {
        public void Start()
        {
            Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
        }

        #region Завдання 1

        private void Task1()
        {
            Containers.IntArray array = new(10);
            Console.Write("Масив: ");
            array.Show();

            Containers.ICalc calc = array;

            try
            {
                Console.Write("Значення для порівняння: ");
                int value = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Елементів менших за {value}: {calc.Less(value)}");
                Console.WriteLine($"Елементів більших за {value}: {calc.Greater(value)}");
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
            Containers.IntArray array = new(10);
            Console.Write("Масив: ");
            array.Show();

            Containers.IOutput2 output = array;

            Console.Write("Парні значення: ");
            output.ShowEven();
            Console.Write("Непарні значення: ");
            output.ShowOdd();
        }

        #endregion

        #region Завдання 3

        private void Task3()
        {
            Containers.IntArray array = new(10);
            Console.Write("Масив: ");
            array.Show();

            Containers.ICalc2 calc = array;

            Console.WriteLine($"Унікальних значень: {calc.CountDistinct()}");

            try
            {
                Console.Write("Значення для підрахунку: ");
                int value = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Елементів, рівних {value}: {calc.EqualToValue(value)}");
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

        #region Завдання 4

        private void Task4()
        {
            Console.WriteLine("1 - телевізор");
            Console.WriteLine("2 - радіо");
            Console.Write("Оберіть пристрій: ");
            string? choice = Console.ReadLine();

            RemoteControl.IRemoteControl device;
            if (choice == "1")
            {
                device = new RemoteControl.Television();
            }
            else if (choice == "2")
            {
                device = new RemoteControl.Radio();
            }
            else
            {
                Console.WriteLine("Невірний вибір");
                return;
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - увімкнути");
                Console.WriteLine("2 - вимкнути");
                Console.WriteLine("3 - вибрати канал");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                try
                {
                    int command = Convert.ToInt32(Console.ReadLine());
                    if (command == 0)
                    {
                        break;
                    }

                    if (command == 1)
                    {
                        device.TurnOn();
                    }
                    else if (command == 2)
                    {
                        device.TurnOff();
                    }
                    else if (command == 3)
                    {
                        Console.Write("Номер каналу: ");
                        int channel = Convert.ToInt32(Console.ReadLine());
                        device.SetChannel(channel);
                    }
                    else
                    {
                        Console.WriteLine("Невірний вибір");
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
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
        }

        #endregion

        #region Завдання 5

        private void Task5()
        {
            Console.Write("Введіть пароль: ");
            string password = Console.ReadLine() ?? "";
            Console.Write("Введіть email: ");
            string email = Console.ReadLine() ?? "";

            Validation.IValidator[] validators =
            {
                new Validation.PasswordValidator(password),
                new Validation.EmailValidator(email)
            };

            bool allValid = true;
            foreach (Validation.IValidator validator in validators)
            {
                if (!validator.Validate())
                {
                    allValid = false;
                }
            }

            Console.WriteLine(allValid ? "Усі дані коректні" : "Є некоректні дані");
        }

        #endregion
    }
}

#region Простір імен Containers

namespace Containers
{
    internal interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }

    internal interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }

    internal interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);
    }

    internal class IntArray : ICalc, IOutput2, ICalc2
    {
        private int[] data;

        public IntArray(int size)
        {
            if (size <= 0)
            {
                throw new ArgumentException("Розмір масиву має бути додатним");
            }

            Random rnd = new();
            data = new int[size];
            for (int i = 0; i < size; i++)
            {
                data[i] = rnd.Next(0, 10);
            }
        }

        public IntArray(int[] values)
        {
            data = new int[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                data[i] = values[i];
            }
        }

        public void Show()
        {
            Console.WriteLine(string.Join(' ', data));
        }

        public int Less(int valueToCompare)
        {
            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] < valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public int Greater(int valueToCompare)
        {
            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] > valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public void ShowEven()
        {
            bool found = false;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 == 0)
                {
                    Console.Write(data[i] + " ");
                    found = true;
                }
            }
            if (!found)
            {
                Console.Write("немає");
            }
            Console.WriteLine();
        }

        public void ShowOdd()
        {
            bool found = false;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 != 0)
                {
                    Console.Write(data[i] + " ");
                    found = true;
                }
            }
            if (!found)
            {
                Console.Write("немає");
            }
            Console.WriteLine();
        }

        public int CountDistinct()
        {
            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                bool seenBefore = false;
                for (int j = 0; j < i; j++)
                {
                    if (data[j] == data[i])
                    {
                        seenBefore = true;
                        break;
                    }
                }
                if (!seenBefore)
                {
                    count++;
                }
            }
            return count;
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }
    }
}

#endregion

#region Простір імен RemoteControl

namespace RemoteControl
{
    internal interface IRemoteControl
    {
        void TurnOn();
        void TurnOff();
        void SetChannel(int channel);
    }

    internal class Television : IRemoteControl
    {
        private const int MaxChannel = 99;
        private bool isOn;
        private int channel = 1;

        public void TurnOn()
        {
            if (isOn)
            {
                Console.WriteLine("Телевізор вже увімкнено");
                return;
            }
            isOn = true;
            Console.WriteLine($"Телевізор увімкнено, канал {channel}");
        }

        public void TurnOff()
        {
            if (!isOn)
            {
                Console.WriteLine("Телевізор вже вимкнено");
                return;
            }
            isOn = false;
            Console.WriteLine("Телевізор вимкнено");
        }

        public void SetChannel(int channel)
        {
            if (!isOn)
            {
                throw new InvalidOperationException("Телевізор вимкнено");
            }
            if (channel < 1 || channel > MaxChannel)
            {
                throw new ArgumentException($"Номер каналу має бути від 1 до {MaxChannel}");
            }
            this.channel = channel;
            Console.WriteLine($"Телевізор: канал {channel}");
        }
    }

    internal class Radio : IRemoteControl
    {
        private const int MaxStation = 20;
        private bool isOn;
        private int station = 1;

        public void TurnOn()
        {
            if (isOn)
            {
                Console.WriteLine("Радіо вже увімкнено");
                return;
            }
            isOn = true;
            Console.WriteLine($"Радіо увімкнено, станція {station}");
        }

        public void TurnOff()
        {
            if (!isOn)
            {
                Console.WriteLine("Радіо вже вимкнено");
                return;
            }
            isOn = false;
            Console.WriteLine("Радіо вимкнено");
        }

        public void SetChannel(int channel)
        {
            if (!isOn)
            {
                throw new InvalidOperationException("Радіо вимкнено");
            }
            if (channel < 1 || channel > MaxStation)
            {
                throw new ArgumentException($"Номер станції має бути від 1 до {MaxStation}");
            }
            station = channel;
            Console.WriteLine($"Радіо: станція {station}");
        }
    }
}

#endregion

#region Простір імен Validation

namespace Validation
{
    internal interface IValidator
    {
        bool Validate();
    }

    internal class PasswordValidator : IValidator
    {
        private string password;

        public PasswordValidator(string password)
        {
            this.password = password;
        }

        public bool Validate()
        {
            if (password.Length < 8)
            {
                Console.WriteLine("Пароль: має бути не менше 8 символів");
                return false;
            }

            bool hasDigit = false;
            bool hasUpper = false;
            bool hasLower = false;

            foreach (char c in password)
            {
                if (c == ' ')
                {
                    Console.WriteLine("Пароль: не повинен містити пробілів");
                    return false;
                }
                if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
                else if (char.IsUpper(c))
                {
                    hasUpper = true;
                }
                else if (char.IsLower(c))
                {
                    hasLower = true;
                }
            }

            if (!hasDigit || !hasUpper || !hasLower)
            {
                Console.WriteLine("Пароль: має містити цифру, велику і малу літеру");
                return false;
            }

            Console.WriteLine("Пароль: коректний");
            return true;
        }
    }

    internal class EmailValidator : IValidator
    {
        private string email;

        public EmailValidator(string email)
        {
            this.email = email;
        }

        public bool Validate()
        {
            if (email.Length == 0)
            {
                Console.WriteLine("Email: порожній рядок");
                return false;
            }
            if (email.Contains(' '))
            {
                Console.WriteLine("Email: не повинен містити пробілів");
                return false;
            }

            int at = email.IndexOf('@');
            if (at <= 0 || at != email.LastIndexOf('@'))
            {
                Console.WriteLine("Email: має містити один символ @ і текст перед ним");
                return false;
            }

            string domain = email.Substring(at + 1);
            if (domain.Length == 0 || !domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.'))
            {
                Console.WriteLine("Email: після @ має бути коректний домен, наприклад example.com");
                return false;
            }

            Console.WriteLine("Email: коректний");
            return true;
        }
    }
}

#endregion