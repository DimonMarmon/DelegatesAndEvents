//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;

//namespace DelegatesAndEvents
//{
//    internal class Task32
//    {
//        static void Main()
//        {

//            Func<int, int, int> Add = (a, b) => a + b;
//            Func<int, int, int> Sub = (a, b) => a - b;
//            Func<int, int, int> Mul = (a, b) => a * b;
//            Func<int, int, int> Div = (a, b) => a / b;

//            Func<int, int, int>[] operations = { Add, Sub, Mul, Div };

//            Console.WriteLine("Func");

//            foreach (var op in operations)
//            {
//                Console.WriteLine(op(10, 3));
//            }

//            Predicate<string> IsEmail = s => s.Contains("@");

//            Predicate<string> IsPhone = s =>
//            {
//                foreach (char c in s)
//                {
//                    if (!char.IsDigit(c) && c != '+')
//                    {
//                        return false;
//                    }
//                }

//                return true;
//            };

//            Predicate<string> IsLong = s => s.Length > 10;

//            List<string> data = new List<string>
//        {
//            "marvel@gmail.com",
//            "+380666161610",
//            "Marvel",
//            "VeryLongStringMarvel616",
//            "12345"
//        };

//            Console.WriteLine("\nIsEmail");

//            foreach (string item in data.FindAll(IsEmail))
//            {
//                Console.WriteLine(item);
//            }

//            Console.WriteLine("\nIsPhone");

//            foreach (string item in data.FindAll(IsPhone))
//            {
//                Console.WriteLine(item);
//            }

//            Console.WriteLine("\nIsLong");

//            foreach (string item in data.FindAll(IsLong))
//            {
//                Console.WriteLine(item);
//            }


//            Action<string> handler1 = msg => Console.WriteLine($"\n[Console] {msg}");
//            Action<string> handler2 = msg => Console.WriteLine($"[File] {msg}");
//            Action<string> handler3 = msg => Console.WriteLine($"[Network] {msg}");
//            Action<string> allHandlers = handler1 + handler2 + handler3;


//            Console.WriteLine("\nAction Multicast");

//            for (int i = 1; i <= 5; i++)
//            {
//                allHandlers($"Message {i}");

//                Console.WriteLine();
//            }

//            Func<int, Func<int, int>> MakeAdder = n => x => x + n;

//            Console.WriteLine("\nClosure");

//            Console.WriteLine(MakeAdder(5)(10));
//        }
//    }
//}
