using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1.    Смоделируйте работу простого калькулятора. Программа должна запрашивать 2 числа, а затем – код операции
//(например, 1 – сложение, 2 – вычитание, 3 – произведение, 4 – частное). После этого на консоль выводится ответ.
//Используйте обработку исключений для защиты от ввода некорректных данных.
namespace HW9_Try_Except
{
    internal class Program
    {
        static int CalcAdd(int a, int b)
        {
            return a + b;
        }
        static int CalcDist(int a, int b)
        {
            return a - b;
        }
        static int CalcMult(int a, int b)
        {
            return a * b;
        }
        static double CalcDiv(int a, int b)
        {            
            return(double) a / b;
        }
        static void Main(string[] args)
        {
            int x, y, m;
            try
            {
                Console.WriteLine("Введите первое число:");
                x = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите второе число:");
                y = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите операцию:\n   1 - сложение\n   2 - вычитание\n   3 - умножение\n   4 - деление");
                m = Convert.ToInt32(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Внимание: введена буква");
                return;
            }
            catch (OverflowException)
            {
                Console.WriteLine("Внимание: слишком большое число");
                return;
            }

            int S = 0;
            bool isFloated = false;
            double SDoub = 0;
            string t="";
            switch (m)
            {
                case 1:
                    {
                        S = CalcAdd(x, y);
                        t = "+";
                        break;
                    }
                case 2:
                    {
                        S = CalcDist(x, y);
                        t = "-";
                        break;
                    }
                case 3:
                    {
                        S = CalcMult(x, y);
                        t= "*";
                        break;
                    }
                case 4:
                    {
                        if (y == 0)
                        {
                            Console.WriteLine("Внимание: обнаружено деление на ноль");
                            return;
                        }
                            SDoub = CalcDiv(x, y);
                        t = "/";
                        isFloated = true;
                            break;
                    }
                default:
                    Console.WriteLine("Внимание: выбран не правильный код операции");
                    break;
            }
            Console.Write($"{x}{t}{y}=");
            Console.WriteLine(isFloated ? SDoub : S);
        }
    }
}

