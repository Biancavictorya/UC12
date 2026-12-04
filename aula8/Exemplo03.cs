double a, b, c, delta, x1, x2;

Console.WriteLine("digite as constantes a, b e c, separadas pela tecla enter");
a = double.Parse(Console.ReadLine());
if(a == 0)
{
    Console.WriteLine("uma equacao quadratica necessita que o valor de a seja diferente de 0");
    return;
}

b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());


delta=(b*b)-4*a*c;

if(delta<0)
{
    Console.WriteLine("este aplicativo ainda nao e capaz de resolver raizes complexas");
    return;
}


x1=-(b+Math.Sqrt(delta))/(2*a);
x2=-(b-Math.Sqrt(delta))/(2*a);

Console.WriteLine($"as raizes para {a} , {b} e {c} sao {x1} e {x2}.");
