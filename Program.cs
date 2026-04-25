using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("exam test");
            Console.WriteLine("Choose the Number required exam");
            Console.WriteLine("1- GMA101");
            Console.WriteLine("2- IPG101");
            Console.WriteLine("3- GBS103");
            string Answers;
            string cho = Console.ReadLine();
            switch (cho)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("the GMA101 exam start ");
                    Console.WriteLine("Q1 :  5 + 3 = x ");
                    Answers = Console.ReadLine();
                    if (Answers == "8")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("correct ^_^ ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("incorrect ): ");
                    }
                    Console.ResetColor();
                    Console.WriteLine("Q2 :  5 * 3 = x ");
                    Answers = Console.ReadLine();
                    if (Answers == "15")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("correct ^_^ ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("incorrect ): ");
                    }
                    Console.ResetColor();
                    Console.WriteLine("Q3 :  6 - 2 = x ");
                    Answers = Console.ReadLine() + 1;
                    if (Answers == "4")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("correct ^_^ ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("incorrect ): ");
                    }
                    Console.ResetColor();
                    Console.WriteLine("the exam is finished");
                    break;


                case "2":
                    Console.Clear();
                    Console.WriteLine("the IPG101 exam start ");
                    Console.WriteLine("Q1 :  int g = ? ");
                    Console.WriteLine("1- number");
                    Console.WriteLine("2- Texts");
                    Console.WriteLine("3- true and false");
                    Answers = Console.ReadLine();
                    if (Answers == "1")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("incorrect ): ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("correct ^_^ ");
                    }
                    Console.ResetColor();
                    Console.WriteLine("Q2 :  string j = ? ");
                    Console.WriteLine("1- number");
                    Console.WriteLine("2- Texts");
                    Console.WriteLine("3- true and false");
                    Answers = Console.ReadLine();
                    if (Answers == "2")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("correct ^_^ ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("incorrect ): ");
                    }

                    Console.WriteLine("the exam is finished");
                    break;


                case "3":
                    Console.Clear();
                    Console.WriteLine("the GBS103 exam start ");
                    Console.WriteLine("Q1 :  What does a computer do?   ");
                    Console.WriteLine("1- He cooks food");
                    Console.WriteLine("2- Digital matters");
                    Console.WriteLine("3- Feeding young children");
                    Answers = Console.ReadLine();
                    if (Answers == "4")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("correct ^_^ ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("incorrect ): ");
                    }

                    Console.ResetColor();
                    Console.WriteLine("Q2 :  Which of the following is an operating system? ");
                    Console.WriteLine("1- windows");
                    Console.WriteLine("2- door");
                    Console.WriteLine("3- fly");
                    Answers = Console.ReadLine();
                    if (Answers == "1")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("correct ^_^ ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("incorrect ): ");
                    }
                    Console.ResetColor();
                    Console.WriteLine("the exam is finished");
                    break;

            }

        }
    }
}
