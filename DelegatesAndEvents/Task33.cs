//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace DelegatesAndEvents
//{
//    internal class Task33
//    {

//        class Button
//        {
//            public event EventHandler<ButtonClickEventArgs> Clicked;

//            private int clickCounter = 0;

//            public string Name { get; set; }

//            public Button(string name)
//            {
//                Name = name;
//            }

//            public void Click()
//            {
//                clickCounter++;

//                ButtonClickEventArgs args = new ButtonClickEventArgs
//                {
//                    ButtonName = Name,
//                    ClickCount = clickCounter,
//                    DateClickTime = DateTime.Now
//                };

//                if (Clicked != null)
//                {
//                    Clicked.Invoke(this, args);
//                }
//            }
//        }

//        class ButtonClickEventArgs : EventArgs
//        {
//            public string ButtonName { get; set; }

//            public int ClickCount { get; set; }

//            public DateTime DateClickTime { get; set; }
//        }

//        class Program
//        {
//            static void Main()
//            {
//                Console.InputEncoding = System.Text.Encoding.UTF8;
//                Console.OutputEncoding = System.Text.Encoding.UTF8;


//                Button button = new Button("SendButton");
//                List<string> logs = new List<string>();

//                int totalClicks = 0;
//                EventHandler<ButtonClickEventArgs> consoleHandler = (sender, e) =>
//                    {
//                        Console.WriteLine($"[Console] {e.ButtonName} | Click #{e.ClickCount} | {e.DateClickTime}");
//                    };

//                EventHandler<ButtonClickEventArgs> counterHandler = (sender, e) =>
//                    {
//                        totalClicks++;
//                    };

//                EventHandler<ButtonClickEventArgs> logHandler = (sender, e) =>
//                    {
//                        logs.Add($"LOG: {e.ButtonName} | Click #{e.ClickCount} | {e.DateClickTime}");
//                    };


//                button.Clicked += consoleHandler;
//                button.Clicked += counterHandler;
//                button.Clicked += logHandler;

//                Console.WriteLine("\nFirst 5 Clicks");
//                for (int i = 0; i < 5; i++)
//                {
//                    button.Click();
//                }

//                Console.WriteLine($"\nЗагальна кількість кліків: {totalClicks}");
//                Console.WriteLine("\nLogs");

//                foreach (string log in logs)
//                {
//                    Console.WriteLine(log);
//                }

//                button.Clicked -= consoleHandler;
//                Console.WriteLine("\nПісля відписення одного обробника");

//                button.Click();
//                button.Click();


//                Console.WriteLine($"\nЗагальна кількість кліків: {totalClicks}");
//                Console.WriteLine("\nLogs");

//                foreach (string log in logs)
//                {
//                    Console.WriteLine(log);
//                }
//            }
//        }
//    }
//}
