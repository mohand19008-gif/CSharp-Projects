using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter your starting number");
            int start =int.Parse( Console.ReadLine());
            Console.WriteLine("enter your ending number");
            int end =int.Parse( Console.ReadLine());
            int sum = 0;
            int i = start;
            while (i<= end)
            {
                sum += i;
                
                i++;
            }
            Console.WriteLine($"The sum of numbers from {start} to {end} is: {sum}");
        }
    }
}
