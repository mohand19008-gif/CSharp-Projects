Console.WriteLine("enter the three numbers:");
int a = int.Parse(Console.ReadLine());
int b = int.Parse(Console.ReadLine());
int c = int.Parse(Console.ReadLine());
if (a > b && a > c)
{
    Console.WriteLine("The largest number is: " + a);
}
else if (b > a && b > c)
{
    Console.WriteLine("The largest number is: " + b);
}
else
{
    Console.WriteLine("The largest number is: " + c);
}
