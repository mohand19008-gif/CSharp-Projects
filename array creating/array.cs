using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] x =
            {
                {11,12,13},{14,15,16},{17,18,19},{20,21,22}
            };
            for(int rows=0; rows<4; rows++)
            {
                for(int col=0; col<3; col++)
                {
                    Console.Write(x[rows,col] + "\t");
                }
                Console.WriteLine();
            }
        }
      
        
       
       
    }
   
}

