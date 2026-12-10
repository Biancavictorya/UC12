double a, b;
string op;

Console.WriteLine("primeiro numero:");
a = double.Parse(Console.ReadLine());
Console.WriteLine("operação (+, -, *, /):");
op = Console.ReadLine();
Console.WriteLine("segundo numero:");
b = double.Parse(Console.ReadLine());

switch (op)
{
    case "+":
    Console.WriteLine($"resultado: {a+b}");
    break;
    case "-":
    Console.WriteLine($"resultado: {a-b}");
    break;
    case "*":
    Console.WriteLine($"resultado: {a*b}");
    break;

case "/":
    if (b == 0)
        {
            Console.WriteLine("nao existe divisao por 0");
        }
    else
    {
  Console.WriteLine($"resultado: {a/b}");
    }
    break;
    default:
    Console.WriteLine("operacao invalida");
    break;
}