using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите длины трёх сторон треугольника:");

        Console.Write("Сторона a: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Сторона b: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Сторона c: ");
        double c = Convert.ToDouble(Console.ReadLine());

        // Проверка существования треугольника
        if (a > 0 && b > 0 && c > 0 &&
            a + b > c &&
            a + c > b &&
            b + c > a)
        {
            Console.WriteLine("Треугольник с такими сторонами существует.");

            // Определение типа треугольника
            if (a == b && b == c)
            {
                Console.WriteLine("Треугольник равносторонний.");
            }
            else if (a == b || a == c || b == c)
            {
                Console.WriteLine("Треугольник равнобедренный.");
            }
            else
            {
                Console.WriteLine("Треугольник разносторонний.");
            }
        }
        else
        {
            Console.WriteLine("Треугольник с такими сторонами не существует.");
        }

        Console.ReadLine();
    }
}