using System;

namespace Exercicio03_CalcularAreaCirculo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("***|CALCULAR ÁREA DE UM CÍRCULO|***\n\n");
            Console.Write("Insira o valor do raio: ");
            double raio = double.Parse(Console.ReadLine());
            double area = Math.PI * Math.Pow(raio, 2);
            Console.WriteLine($"O valor da área do círculo é {area.ToString("F4")}");
        }
    }
}