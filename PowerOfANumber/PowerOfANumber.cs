using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace power_of_a_num
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int f = 1, x, y;
            Console.WriteLine("Enter the base number:");
            x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the power:");
            y = Convert.ToInt32(Console.ReadLine());
            int i = 1;
            while(i<=y)
            {
                f = f * x;
                i++;
            }
            Console.WriteLine("The result is: {0}", f);
        }
    }
}
