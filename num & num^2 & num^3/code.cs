using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace العدد_وتربيعه_وتكعيبه
{
    internal class Program
    {
        static void Main(string[] args)
        {
       
            int i = 1;
            while (i <= 10)
            {
                Console.WriteLine(i + "\t" + i * i + "\t" + i * i * i);
                i++;
            }
        }
    }
}
