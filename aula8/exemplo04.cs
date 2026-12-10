double a, b, c, delta, deltaC, x1, x2;

Console.WriteLine("digite as constantes a, b e c,"+ " separadas pela tecla ENTER");
a = double.Parse(Console.ReadLine());
if(a == 0)
{
    Console.WriteLine("uma equacao quadratica" + 
    " necessita que o valor de a" + 
    " seja diferente de 0");
    return;
}

b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());


delta=(b*b)-4*a*c;

if(delta>0)
{
    x1=(-b+Math.Sqrt(delta))/(2*a);
    x2=(-b-Math.Sqrt(delta))/(2*a);

    Console.WriteLine($"as raizes para {a} , {b} e {c} sao x1 = {x1} e x2 = {x2}");
}

else
{
    Console.WriteLine("voce vai ter duas raizes complexas");
   
   deltaC=Math.Sqrt(-delta);

   Console.WriteLine($"as raizes para {a} , {b} e {c} sao");
   Console.WriteLine($"x1 = {-b}+{(deltaC)/(2*a)}1"); 
   Console.WriteLine($"x2 = {-b}-{(deltaC)/(2*a)}i");
}



