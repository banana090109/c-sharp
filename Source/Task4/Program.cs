using System;

namespace Task4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть cторону A: ");
            double.TryParse(Console.ReadLine(), out double a);
            Console.Write("Введіть cторону B: ");
            double.TryParse(Console.ReadLine(), out double b);
            Console.Write("Введіть cторону С: ");
            double.TryParse(Console.ReadLine(), out double c);

            if (IsValidTriangle(a, b, c))
            {
                Console.WriteLine("Усе гуд воно працює");
                Console.WriteLine("Периметр трикутника: " + GetPerimeter(a, b, c));
                Console.WriteLine($"Площа трикутника: {GetArea(a, b, c):F2}");
                Console.WriteLine($"Тип трикутника: {GetTriangleType(a, b, c):F2}");
            }
            else
            {
                Console.WriteLine("Cторони не додатні або ці сторони не сумісні, перероблюй грибочок");
            }
        }

        static public bool IsValidTriangle(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
            {
                return false;
            }

            else if (a + b > c && a + c > b && b + c > a)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        static public double GetPerimeter(double a, double b, double c)
        {
            return a + b + c;

        }

        static public double GetArea(double a, double b, double c)
        {
            double sp = (a + b + c) / 2;
            return Math.Sqrt(sp * (sp - a) * (sp - b) * (sp - c));
        }

        static public string GetTriangleType(double a, double b, double c)
        {
            if (a == b && b == c && a == c)
            {
                return "рівносторонній";
            }

            else if (a == b || b == c || a == c)
            {
                return "рівнобедрений";
            }

            else if (a * a + b * b == c * c || a * a + c * c == b * b || b * b + c * c == a * a)
            {
                return "прямокутний";
            }
            else
            {
                return "довільний";
            }
        }
    }
}
