double notas, media, soma;
int n;

soma = 0;
Console.WriteLine("quantas notas?");
n = int.Parse(Console.ReadLine());
Console.WriteLine("digite as notas:");

for (int i = 1; i <= n; i++)
{
    notas = double.Parse(Console.ReadLine());
    soma += notas;
}
media = soma / n;
if (media >= 7)
{
    Console.WriteLine("aprovado");
}
else
{
    Console.WriteLine("reprovado");
}