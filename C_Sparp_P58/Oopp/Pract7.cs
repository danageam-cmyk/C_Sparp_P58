//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace C_Sharp_P58.Oopp
//{
//    internal class Pract7
//    {
//        public void Run()
//        {
//            Array arr = new() { Data = [6 ,1, 2, 0, 3, 4, 5] };
//            String addon;
//            if (arr is IMath math)
//            {
//                addon = $" min: {math.Min()}, avg: {math.Avg():F2}, includes 3: {math.Search(3)}, max: {math.Max()}, includes 7: {math.Search(7)}";
//            }
//            else addon = "-- END OF MASAGE--";
          


////            if(arr is IOutput otp)
////            {
////                otp.Show();
////                Console.WriteLine();
////                otp.Show(addon);
////                Console.WriteLine();
////            }
////            else
////            {
////                Console.WriteLine("Object does not implement IOutput");
////            }

////            //if (arr is ISort srt)
//            //{
                
//            //char key = Console.ReadKey().KeyChar;
//            //    switch (srt)
//            //    {
//            //        case '1':
//        //    //            srt.SortAsc();
//        //    //            break;
//        //    //        case '2':
//        //    //            srt.SortDesc();
//        //    //            break;
//        //        }
                   
            
                
//        //         srt.SortDesc();
//        //        arr.Show("-- DESC--");
//        //        Console.WriteLine();
//        //    }
//        //}





//        interface IOutput
//        {
//            void Show();
//            void Show(String addon);
//        }
//        interface IMath
//        {
//            int Max();

//            int Min();

//            float Avg();

//            bool Search(int valieToSearch);
//        }
//        interface ISort
//        {
//            void SortAsc();
//            void SortDesc();
//            void SortByParam(bool isAsc);
//        }

//        class Array : IOutput , IMath , ISort
//        {
//            public int[] Data { get; set; } = [];

//            public float Avg() => (float)Data.Average();
          
            

//            public int Max() => Data.Max();


//            public int Min() => Data.Min();


//            public bool Search(int valieToSearch) =>
//                Data.Any(x => x == valieToSearch);
            

//            public void Show()
//            {
//                Console.Write(String.Join(", ", Data));
//            }

//            public void Show(string addon)
//            {
//                Show();
//                Console.Write(addon);
//            }

//            public void SortAsc()
//            {
//                Data.Sort();
//            }

//            public void SortByParam(bool isAsc)
//            {
//                if (isAsc) SortAsc(); else SortDesc();
                
//            }

//            public void SortDesc()
//            {
//                Data.Sort((a,b) => b.CompareTo(a));
//            }
//        }

//    }
//}
