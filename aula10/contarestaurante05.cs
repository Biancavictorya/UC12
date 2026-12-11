double conta, total, valor;
int pessoas;

Console.WriteLine("quanto deu a conta");
conta = double.Parse(Console.ReadLine());

Console.WriteLine("quantas pessoas");
pessoas = int.Parse(Console.ReadLine());

total = conta + conta * 10/100;
valor = total / pessoas;

Console.WriteLine($"o total da conta é: {total}");
Console.WriteLine($"o valor por pessoa é: {valor}");