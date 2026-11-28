using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    public class Classes
    {
        private   int x;// поле в мажах классу
        protected int y; // поле доступно у спадкових класах
        public    int w; // поле доступне у всіх класів (не рекоменд)

        // Properties - властивості Крнсрукціі щоформують аксесори 

        public int X { get;  set;  }




        private int _y;

        public int Y {
            get => -y;
            set{
                _y = value;
                Console.WriteLine($"Зафіксована зміна Y = {value}");
            }
        }


        public int A { get; private set; }


        public int B { get=> 10; }

        public int C { get; init; }

        public String TypeName { get => this.GetType().Name; }

        //
        public Classes()
        {
            A = 10;
        }

        public Classes(int a)
        {
            A = a;
        }

        private Classes(int a, int c)
        {
            A = a;
            C = c;
        }

        public void Demo() // доступний з  усіх класів (для методів - Ок)
        {
            Console.WriteLine("Типи даних. Класи");
            Y = 10;
            Console.WriteLine(Y);

            Console.WriteLine("Type of object: " + TypeName);

        }

        class SubClass
        {
            public int Sub { get; set; }
        }


    }
}




/* Типи даних. Класи.
 * Типи даних у С# (.NET) - це об'єкти, які формуються (набираються) із 
 * заданого переліку "будівельних блоків". Їх перелік та особливості
 * використкння 
 * - э декілька модиф вилності для тип та їх частин
 * publik private internal - для типів 
 * protected - для елементів
 * internal - для типів
 * 
 *
 * 
 * 
 */