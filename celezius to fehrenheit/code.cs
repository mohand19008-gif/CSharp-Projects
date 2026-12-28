
// convert celezius to fahrenheit  

Console.WriteLine("Enter temperature in Celsius: ");
int celsius = Convert.ToInt32(Console.ReadLine());
int fahrenheit = (celsius * 9 / 5) + 32;
Console.WriteLine("Temperature in Fahrenheit: " + fahrenheit);
int kelvin = celsius + 273;
Console.WriteLine("Temperature in Kelvin: " + kelvin);
