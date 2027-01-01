using System;

namespace Exercicio10_MaiorInteiro
{
    class Program
    {
        static void Main(string[] args)
        {
            int maiorInteiro = 0;

            Console.WriteLine("######## - DESCUBRA O MAIOR NÚMERO INTEIRO INSERIDO - ########");
            Console.Write("Insira os número inteiros (ex: 1 2 3) separados com espaço: ");
            int[] numerosInteiro = Array.ConvertAll(Console.ReadLine().Split(' '),int.Parse);

            if (numerosInteiro[0] > numerosInteiro[1] && numerosInteiro[0] > numerosInteiro[2])
            {
                maiorInteiro = numerosInteiro[0];
            }else if (numerosInteiro[1] > numerosInteiro[0] && numerosInteiro[1] > numerosInteiro[2])
            {
                maiorInteiro = numerosInteiro[1];
            }
            else
            {
                maiorInteiro = numerosInteiro[2];
            }

            Console.WriteLine($"O maior número inteiro inseiro é: {maiorInteiro}");
        }   
    }
}