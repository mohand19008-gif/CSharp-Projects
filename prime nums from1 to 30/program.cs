
using System;

class Program
{
    static void Main()
    {
        for (int i = 2; i <= 30; i++)
        {
            bool x = true;

            for (int j = 2; j < i; j++)
            {
                if (i % j == 0)
                {
                 x = false;
                    break;
                }
            }

            if (x)
            {
                Console.WriteLine(i);
            }
        }
    }
}
