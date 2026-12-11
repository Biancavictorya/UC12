
double Farenheit, Celsius, Kelvin;

do
{
    Console.WriteLine("temperatura em farenheit:");
    Farenheit = double.Parse(Console.ReadLine());
    Celsius = (Farenheit - 32) / 1.8;
    Kelvin = Celsius + 273.15;
    Console.WriteLine($"Celsius: {Celsius}");
    Console.WriteLine($"Kelvin: {Kelvin}");
} while (Farenheit != 0);