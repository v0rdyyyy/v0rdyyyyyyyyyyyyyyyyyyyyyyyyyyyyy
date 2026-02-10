using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
        static void Main(string[] args)
        {
                internal class Program
                {
                static double plus(double x, double y)
                { return x + y; }
                static double minus(double x, double y)
                { return x - y; }
                static double tipaumnojenie(double x, double y)
                { return x * y; }
                static double podelenie(double x, double y)
                { return x / y; }

                static void Main(string[] args)
                {
                    string operation;
                    Console.WriteLine("Введите первое число");
                    double num1 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Выберите знак операции +, -, *, /");
                    Console.WriteLine("Ваш выбор: ");
                    operation = Console.ReadLine();
                    Console.WriteLine("Введите второе число");
                    double num2 = Convert.ToInt32(Console.ReadLine());
                    double result = 0;
                    switch (operation)
                    {
                        case "+":
                            result = plus(num1, num2);
                            break;
                        case "-":
                            result = minus(num1, num2);
                            break;
                        case "*":
                            result = tipaumnojenie(num1, num2);
                            break;
                        case "/":
                            if (num2 == 0)
                            {
                                Console.WriteLine("Делить на ноль нельзя");
                            }
                            else
                            {
                                result = podelenie(num1, num2);
                            }
                            break;
                        default:
                            Console.WriteLine("Введите коректное действие");
                            break;
                    }
                    Console.WriteLine();
                    if (num2 != 0)
                    {
                        Console.WriteLine($"Ответ: {num1} {operation} {num2} = {result}");
                    }    
                }       
        }
}
