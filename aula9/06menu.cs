int opcao;
double t;

do
{
    Console.WriteLine("1 - Celsius para fahrenheit:");
    Console.WriteLine("2 - Fahrenheit para celsius");
    Console.Write("0 -sair ");
    Console.WriteLine("opcao: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine("graus celsius: ");
            t = double.Parse(Console.ReadLine());
            Console.WriteLine($"{t * 1.8 + 32} F");
            break;
        case 2:
            Console.WriteLine("graus fahrenheit: ");
            t = double.Parse(Console.ReadLine());
            Console.WriteLine($"{(t - 32) /1.8} C");
            break;
        case 0:
            Console.WriteLine("ate logo");
            break;
        default:
            Console.WriteLine("opcao invalida");
            break;
    }
} while (opcao != 0);
