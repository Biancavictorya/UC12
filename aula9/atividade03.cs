string nome;
int idade, ano;

{
    Console.WriteLine("qual seu nome?");
    nome = Console.ReadLine();
    Console.WriteLine("qual seu ano de nascimento?");
    ano = int.Parse(Console.ReadLine());
    idade = 2026 - ano;
    Console.WriteLine($"Olá, {nome}! Você faz {idade} anos em 2026.");
}