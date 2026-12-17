using System;

class Program
{
    static double F(double x)
    {
        return x * x * x - 0.2 * x * x + 0.4 * x - 1.4;
    }

    static void Main()
    {
        Console.Write("Введите a: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите b: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите h: ");
        double h = Convert.ToDouble(Console.ReadLine());

        double x1 = a;
        double x2 = x1 + h;
        double y1 = F(x1);

        while (x2 < b)
        {
            double y2 = F(x2);

            if (y1 * y2 < 0)
            {
                Console.WriteLine($"[{x1:0.###}; {x2:0.###}]");
            }

            x1 = x2;
            x2 = x1 + h;
            y1 = y2;
        }
    }
}
