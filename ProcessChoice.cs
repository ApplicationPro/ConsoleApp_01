using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_01
{
    internal class ProcessChoice
    {
        public void Process(int choice)
        {
            double num1 = 0;
            double num2 = 0;
            double result = 0;

            switch (choice)
            {
                case 1:
                    // Addition
                    Console.Write("\t Enter the first number: ");
                    while (!double.TryParse(Console.ReadLine(), out num1))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }
                    Console.Write("\t Enter the second number: ");
                    while (!double.TryParse(Console.ReadLine(), out num2))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }
                    result = num1 + num2;
                    Console.WriteLine($"\t Result: {num1} + {num2} = {result}");
                    break;

                case 2:
                    // Subtraction
                    Console.Write("\t Enter the first number: ");
                    while (!double.TryParse(Console.ReadLine(), out num1))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }
                    Console.Write("\t Enter the second number: ");
                    while (!double.TryParse(Console.ReadLine(), out num2))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }
                    result = num1 - num2;
                    Console.WriteLine($"\t Result: {num1} - {num2} = {result}");
                    break;

                case 3:
                    // Multiplication
                    Console.Write("\t Enter the first number: ");
                    while (!double.TryParse(Console.ReadLine(), out num1))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }
                    Console.Write("\t Enter the second number: ");
                    while (!double.TryParse(Console.ReadLine(), out num2))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }
                    result = num1 * num2;
                    Console.WriteLine($"\t Result: {num1} * {num2} = {result}");
                    break;

                case 4:
                    // Division
                    Console.Write("\t Enter the first number: ");
                    while (!double.TryParse(Console.ReadLine(), out num1))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }
                    Console.Write("\t Enter the second number: ");
                    while (!double.TryParse(Console.ReadLine(), out num2))
                    {
                        Console.Write("\t Enter a valid number (ex. 100.01): ");
                    }

                    if (num2 != 0)
                    {
                        result = num1 / num2;
                        Console.WriteLine($"\t Result: {num1} / {num2} = {result}");
                    }
                    else
                    {
                        Console.WriteLine("\t Error: Division by zero is not valid.");
                    }
                    break;

                default:
                    Console.WriteLine("\t Invalid option.");
                    break;
            }
        }
    }
}
