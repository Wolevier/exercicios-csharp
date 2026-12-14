using System;

namespace Exercicios02_SomaInteiros
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CALCULADORA DE IDADE\n\n");
            int anoAtual = DateTime.Now.Year;
            Console.Write("Insira o ano do seu nascimento: ");
            int anoNascimento = int.Parse(Console.ReadLine());

            Console.WriteLine($"Sua idade é {anoAtual - anoNascimento} anos");

        }
    }
}