double largura, altura, area, perimetro;

{
    Console.WriteLine("qual a altura:");
    altura = double.Parse(Console.ReadLine());
    Console.WriteLine("qual a largura");
    largura = double.Parse(Console.ReadLine());
}

area = largura * altura;
perimetro = 2 * (largura + altura);

Console.WriteLine($"area: {area}");
Console.WriteLine($"perimetro: {perimetro}");
