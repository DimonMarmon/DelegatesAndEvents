//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace DelegatesAndEvents
//{
//    internal class Task31
//    {
//        delegate void Logger(string level, string message);

//        class Program
//        {
//            static void ConsoleLog(string level, string message)
//            {
//                Console.WriteLine($"[Console] {level}: {message}");
//            }

//            static void FileLog(string level, string message)
//            {
//                Console.WriteLine($"[File] {level}: {message}");
//            }

//            static void NetworkLog(string level, string message)
//            {
//                Console.WriteLine($"[Network] {level}: {message}");
//            }

//            static void Main()
//            {
//                Console.InputEncoding = System.Text.Encoding.UTF8;
//                Console.OutputEncoding = System.Text.Encoding.UTF8;
//                Logger all = ConsoleLog;

//                all += FileLog;
//                all += NetworkLog;


//                Console.WriteLine("\nУсі методи");
//                all("INFO", "System started");


//                all -= FileLog;

//                Console.WriteLine("\nПісля видалення FileLog");
//                all("WARNING", "Мало пам'яті");

//                Console.WriteLine("\nInvocation List");

//                Delegate[] methods = all.GetInvocationList();

//                for (int i = 0; i < methods.Length; i++)
//                {
//                    Console.WriteLine(methods[i].Method.Name);
//                }
//            }
//        }
//    }
//}
