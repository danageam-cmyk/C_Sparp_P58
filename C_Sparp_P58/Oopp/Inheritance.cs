//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace C_Sharp_P58.Oopp
//{
//    internal class Inheritance
//    {
//        public void Run()
//        {
//            Worker[] workers =
//            {
//                new Builder("Petrovych", 50000),
//                new Sailor("Palych", 100000),
//                new Builder("Sanych", 55000),

//            };
//            foreach (var worker in workers)
//            {
//                Console.WriteLine(worker);
//            }
//            Pasport[] pasports =
//            {
//              new Pasport("Petrovych", "AB123456"),
//              new Pasport("Lukych", "CD123456", new  DateOnly(2000,12,31)),
//              new ForeingPasport("Tarasich", "CA47345", visas:["Germany", "Italy"]),
//              new ForeingPasport("Mikhalich", "CA07845", new DateOnly(2000,12,31),["Germany", "Italy"])
//            };
//            foreach (var pass in pasports) { Console.WriteLine(pass); }
         
//        }
//    }


//    internal class Zoo
//    {
//        Zoo[] tvar =
//            {}
//    }

//    class Tiger
//    {

//    }

//    class Croc
//    {

//    }

//    class Keng
//    {

//    }

//    class ForeingPasport : Pasport
//    {
//        public String[] Visas { get; set; } = [];
//        public ForeingPasport(String name, String number, DateOnly? issuedAt = null , String[]? visas = null)
//            : base(name, number, issuedAt)
//        {
//            Visas = visas ?? [];
//        }
//        public override string ToString() => $"{base.ToString()}, visas: {String.Join(',', Visas)}";
        
//    }

//    class Pasport
//    {
//        public String Name { get; set; } = null!;
//        public String Number { get; set; } = null!;
//        public DateOnly IssuedAt { get; set; }

//        public Pasport(String name, String number, DateOnly? issuedAt = null)
//        {
//            Name = name;
//            Number = number;
//            IssuedAt = issuedAt ?? DateOnly.FromDateTime(DateTime.Today);
//        }

//        public override string ToString() => $"{Name} , number: {Number}, iat : {IssuedAt}";
        

//    }
    
//    class Worker
//    {
//        public String Name { get; set; } = null!;
//        public double Salary { get; set; }
//        public String Title { get; set; } = null!;

//        public Worker(String name, String title, double salary)
//        {
//            Name = name;
//            Title = title;
//            Salary = salary;
//        }

//        public override string ToString() => $"{Name}, the {Title}, salary - ₴{Salary}";
//    }

//    class Builder : Worker
//    {
//        public Builder(String name, double salary)
//            : base(name, "Builder", salary)
//        { }
//    }

//    class Sailor : Worker
//    {
//        public Sailor(String name, double salary)
//            : base(name, nameof(Sailor), salary)
//        { }
//    }




//    internal class Product
//    {
//        private String _name = "";
//        public String Name { get => _name; set { _name = value; } }

//        public Product(String name)
//        {
//            _name = name;
//        }
//        public override string ToString()
//        {
//            return Name;
//        }
//    }

//    // спадкування - ":", у .NET дозволяється лише один базовий клас
//    internal class Laptop : Product
//    {
//        public String Manufacturer { get; set; } = "";

//        // делегування конструктора: декларація про попередній виклик
//        // конструктора базового класу (base)
//        public Laptop(String name, String manufacturer) : base(name)
//        {

//            // _name = name // поля, описані як private, недоступні у спадковому класі
//            // Name = name; // public поля залишаються доступними
//            this.Manufacturer = manufacturer;
//            // base.Name = name; // base - аналог this тільки для звернення до батьківського класу
//        }
//        public override string ToString()
//        {
//            return Name + Manufacturer;
//        }
//    }
//}


///* Product [Product(name) ->{_name}, Name]
// * 
// * Laptop:Product 
// *             через відкриті методи/конструктори є доступ до приват полів
// *           /<------------------------------------------<-\  
// *          /               доступ до приват недозволено    \
// *         /              /<--------------------------<-\    \
// * [ [Product(name) ->{_name}<-Name] Manufacturer Laptop():base(name) ]
// *    <-------- base ------------->  <------ this ------->
// *    
// *    
// * Product [Product(name) ->{_name}, Name, ToString()]   
// * Laptop:Product 
// * [ [Product(name) ->{_name}, Name, ToString()] Manufacturer, Laptop(), ToString() ]
// *                                      |                                   |
// *                                      base.ToString()                   this.ToString()
// */
///* ООП - об'єктно-орієнтована парадигма програмування
// * Центральне поняття - об'єкт - поєднання властивостей та поведінки.
// * Властивості - дані, що зберігаються в об'єкті і представляються полями
// * Поведінка - активність, що її може виконувати об'єкт, представлена методами.
// * 
// * Класи - типи даних, які описують структуру об'єктів
// * Об'єкти - це екземпляри (instance) класів. Для створення об'єкту необхідно
// *  вказати клас - "креслення", "зразок" за яким він буде створюватись.
// *  
// * Успадкування - механізм утворення нових типів на базі вже наявних типів,
// *  також відомий як "розширення" (extension), що відповідає сенсу механізму.
// *  При цьому розрізняють успадкування зі збереженням типізації та
// *  Mixin - поєднання методів без збереження даних про тип.
// *  
// * Абстрагування (узагальнення, генералізація) - створення абстрактних типів,
// *  які поєднують у собі ряд конкретних типів, наприклад тип Product узагальнює
// *  такі типи як Laptop, Display тощо
// */