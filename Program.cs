Console.WriteLine("---media notas---");
Console.Write("NOTA 1: ");
double nota01 = Convert.ToDouble(Console.ReadLine());
Console.Write("NOTA 2: ");
double nota02 = Convert.ToDouble(Console.ReadLine());
Console.Write("NOTA 3: ");
double nota03 = Convert.ToDouble(Console.ReadLine());
Console.Write("NOTA 4: ");
double nota04 = Convert.ToDouble(Console.ReadLine());
if (nota01 < 0 || nota01 > 10 || nota02 < 0 || nota02 > 10 || nota03 < 0 || nota03 > 10 || nota04 < 0 || nota04 > 10)
{
    Console.WriteLine("DIGITE UMA NOTA VALIDA!");
}
else
{
    double media = ((nota01 + nota02 + nota03 + nota04) / 4); 
Console.WriteLine($"Sua media é: {media:N1}");
if (media > 6)
{
    Console.WriteLine("Aprovado!");
}
if (media >= 5 && media <= 6)
{
    Console.WriteLine("Em recuperaçaõ");
}
if (media < 5)
{
    Console.WriteLine("reprovado");
}

}
