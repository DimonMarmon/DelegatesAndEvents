//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace DelegatesAndEvents
//{
//    internal class Task34
//    {

//        static T[] Filter<T>(T[] arr, Predicate<T> pred)
//        {
//            List<T> result = new List<T>();
//            foreach (T item in arr)
//            {
//                if (pred(item))
//                {
//                    result.Add(item);
//                }
//            }

//            return result.ToArray();
//        }

//        static R[] Transform<T, R>(T[] arr, Func<T, R> selector)
//        {
//            List<R> result = new List<R>();

//            foreach (T item in arr)
//            {
//                result.Add(selector(item));
//            }

//            return result.ToArray();
//        }


//        static Func<T, bool> And<T>(Predicate<T> a,Predicate<T> b)
//        {
//            return x => a(x) && b(x);
//        }

//        static void Main()
//        {

//            int[] numbers = {2, 5, 8, 12, 15, 18, 21, 30};

//            Predicate<int> isEven = x => x % 2 == 0;
//            Predicate<int> greaterThan10 = x => x > 10;
//            Func<int, bool> combined = And(isEven, greaterThan10);


//            int[] filtered = Filter(numbers, new Predicate<int>(combined));
//            Console.WriteLine("\nFilter");

//            foreach (int n in filtered)
//            {
//                Console.WriteLine(n);
//            }

//            string[] words =
//            {
//                "Apple",
//                "Banana",
//                "Watermelon",
//                "Kiwi"
//            };

//            int[] lengths = Transform(words, s => s.Length);

//            Console.WriteLine("\nTransform");

//            foreach (int len in lengths)
//            {
//                Console.WriteLine(len);
//            }
//        }

//    }
//}
