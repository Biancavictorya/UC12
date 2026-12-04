string nome;
int idade;

Console.WriteLine("digite seu nome e sua idade apertando enter");

nome = Console.ReadLine();
idade=int.Parse(Console.ReadLine());

//Console.WriteLine("seu nome e " + nome + " e sua idade e " + idade + " anos.");

Console.WriteLine($"seu nome e {nome} e sua idade e {idade} anos.");