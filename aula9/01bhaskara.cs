double a, b, c, delta, deltaC, x1, x2;

Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine());

if (a == 0)
{
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0");
    return;
}

b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());

delta = (b * b) - 4 * a * c;

if (delta >= 0)
{
    x1 = (-b + Math.Sqrt(delta)) / (2 * a);
    x2 = (-b - Math.Sqrt(delta)) / (2 * a);

    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
        $"sao {x1} e {x2}.");
}
else
{
    Console.WriteLine("Voce tem duas raizes complexas");

    deltaC = Math.Sqrt(-delta);

    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    Console.WriteLine($"x1 = {-b / (2 * a)} + {deltaC / (2 * a)}i");
    Console.WriteLine($"x2 = {-b / (2 * a)} - {deltaC / (2 * a)}i");
}
