using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Console Application";
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Gray;

            string message = "Welcome To Console Application";
            bool continueRunning = true;
            string input;
            int choice;

            while (continueRunning)
            {
                Console.Clear();
                Console.WriteLine("\t" + message);
                Console.WriteLine($"\n Today: {DateTime.Now.ToShortDateString()}");
                Console.WriteLine("\n");
                Console.WriteLine("\t ********************************");
                Console.WriteLine("\t *   Choose an operation        *");
                Console.WriteLine("\t *     1. Addition (+)          *");
                Console.WriteLine("\t *     2. Subtraction (-)       *");
                Console.WriteLine("\t *     3. Multiplication (*)    *");
                Console.WriteLine("\t *     4. Division (/)          *");
                Console.WriteLine("\t *     5. Exit                  *");
                Console.WriteLine("\t ********************************");

                Console.Write(" Choose an operation: ");
                input = Console.ReadLine();

                if (int.TryParse(input, out choice) && (choice >= 1 && choice <= 5))
                {
                    if (choice == 5)
                    {
                        Console.Write("\n Are you sure you want to exit? (y/n): ");
                        string confirmation = Console.ReadLine().ToLower();

                        if (confirmation == "y")
                        {
                            Console.WriteLine("\n Thank you for using the application");
                            continueRunning = false;
                            Console.WriteLine("\n Press any key to exit ...");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("\n Returning to the menu ...");
                        }
                    }
                    else
                    {
                        ProcessChoice P = new ProcessChoice();
                        P.Process(choice);
                    }
                }
                else
                {
                    Console.WriteLine("\n Invalid input. Please choose 1, 2, 3, 4, or 5.");
                }

                if (continueRunning)
                {
                    Console.WriteLine("\n Press any key to return ...");
                    Console.ReadKey();
                }
            }
        }
    }
}
