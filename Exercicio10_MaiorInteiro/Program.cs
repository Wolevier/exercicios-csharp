using System;

namespace Exercicio10_MaiorInteiro
{
    class Program
    {
        static void Main(string[] args)
        {
            int maiorInteiro;
            Console.WriteLine("######## - DESCUBRA O MAIOR NÚMERO INTEIRO INSERIDO - ########");
            Console.Write("Insira os números inteiros (ex: 1 2 3) separados com espaço: ");
            int[] numerosInteiro = Array.ConvertAll(Console.ReadLine().Split(' '),int.Parse);
            maiorInteiro = IdentificarMaiorInteiro(numerosInteiro);
            Console.WriteLine($"O maior número inteiro inserido é: {maiorInteiro}");
        }   

        static int IdentificarMaiorInteiro(int[] numeroInteiro)
        {
            int maiorInteiro;
            if (numeroInteiro[0] >= numeroInteiro[1] && numeroInteiro[0] >= numeroInteiro[2])
            {
                maiorInteiro = numeroInteiro[0];
            }
            else if (numeroInteiro[1] >= numeroInteiro[2])
            {
                maiorInteiro = numeroInteiro[1];
            }
            else
            {
                maiorInteiro = numeroInteiro[2];
            }

            return maiorInteiro;
        }
    }
}