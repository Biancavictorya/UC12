double peso, altura, imc;

Console.WriteLine("qual o peso:");
peso = double.Parse(Console.ReadLine());

Console.WriteLine("qual a altura:");
altura = double.Parse(Console.ReadLine());

imc = peso / (altura * altura);
Console.WriteLine($"o imc é: {imc}");

if (imc < 18.5)
{
    Console.WriteLine("abaixo do peso");
}
else if (imc >= 18.5 && imc <= 24.9)
{
    Console.WriteLine("peso normal");
}
else if (imc >= 25 && imc <= 29.9)
{
    Console.WriteLine("sobrepeso");
}
else if (imc >= 30)
{
    Console.WriteLine("obesidade");
}

