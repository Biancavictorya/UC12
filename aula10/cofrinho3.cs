double deposito, meta, saldo, mes;



Console.WriteLine("qual o valor do deposito:");
deposito = double.Parse(Console.ReadLine());
Console.WriteLine("qual o valor da meta:");
meta = double.Parse(Console.ReadLine());
saldo = 0;
mes = 0;

while (saldo < meta)
{
    saldo += deposito;
    mes++;

    Console.WriteLine($"mes:{mes}: saldo:{saldo}");
}

Console.WriteLine($"meta atingida em {mes} meses, com {saldo} de saldo");

























