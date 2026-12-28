using System;

class Program
{
    static void Main()
    {
        double x, sum = 1, term = 1;

        Console.Write("Enter x: ");
        x = double.Parse(Console.ReadLine());

        for (int i = 1; i <= 20; i++)
        {
            term = term * x / i;
            sum = sum + term;
        }

        Console.WriteLine("e^x = " + sum);
    }
}
