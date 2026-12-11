int N, i,soma;

soma = 0;

Console.WriteLine("digite um  numero inteiro:");
N = int.Parse(Console.ReadLine());

for (i = 1; i <= N; i++)
{
soma = soma + i;
}
Console.WriteLine($"soma de 1 ate {N}: {soma}");