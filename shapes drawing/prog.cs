using System;

class Program
{
    static void Main()
    {
        // First shape: مثلث
        for (int i = 1; i <= 7; i++)
        {
            for (int j = 1; j <= 7 - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        Console.WriteLine();


      

        // Second shape: مثلث معكوس
        for (int i = 7; i >= 1; i--)
        {
            for (int j = 1; j <= 7 - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        Console.WriteLine();



      

        // Third shape: نجمه
        for (int i = 1; i <= 6; i++)
        {
            for (int j = 1; j <= 6 - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        for (int i = 5; i >= 1; i--)
        {
            for (int j = 1; j <= 6 - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }
    }
}
