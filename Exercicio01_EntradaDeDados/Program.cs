using System;
using System.Globalization;

namespace Exercicio01_EntradaDeDados
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Entre com o seu nome completo:");
            string nomeCompleto = Console.ReadLine();
            Console.WriteLine ("Quantos quartos tem na sua casa? ");
            int quantQuartos = int.Parse(Console.ReadLine());
            Console.WriteLine("Entre com o preço de um produto: ");
            double precoProduto = double.Parse(Console.ReadLine());
            Console.WriteLine("Entre com seu último nome, idade e altura (tudo na mesma linha)");
            string[] dadosPessoais = Console.ReadLine().Split(" ");

            Console.WriteLine($"Revise seus dados abaixo:\nNome Completo: {nomeCompleto}\nQuantidade de quartos: {quantQuartos}\nPreço do Produto:{precoProduto.ToString("F2",CultureInfo.InvariantCulture)}\nSobrenome: {dadosPessoais[0]}\nIdade: {dadosPessoais[1]}\nAltura: {dadosPessoais[2]}");
        }
    }
}