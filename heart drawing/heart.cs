
using System;

class Program
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine("   ***     ***");
        Console.WriteLine("  *****   *****");
        Console.WriteLine(" ******* *******");
        Console.WriteLine("***************");
        Console.WriteLine("***************");

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("   ");

        Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine("  ***********");
        Console.WriteLine("   *********");
        Console.WriteLine("    *******");
        Console.WriteLine("     *****");
        Console.WriteLine("      ***");
        Console.WriteLine("       *");

        Console.ResetColor();
    }
}
