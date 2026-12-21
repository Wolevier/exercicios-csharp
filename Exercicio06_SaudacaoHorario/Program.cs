using System;

namespace Exercicio06_SaudacaoHorario
{
    class Program
    {
        static void Main(string[] args)
        {
            string saudacao;
            Console.WriteLine("====== | APLICATIVO DE SAUDAÇÃO | ======");
            Console.Write("Qual seu nome? ");
            string nome = Console.ReadLine();
            Console.Write("Insira a hora atual: ");
            int[] horaAtual = Array.ConvertAll(Console.ReadLine().Split(':'), int.Parse);
            if (horaAtual[0] < 12)
            {
                saudacao = "Bom dia";
            }
            else if (horaAtual[0] >= 12 && horaAtual[0] < 18)
            {
                saudacao = "Boa tarde";
            }
            else
            {
                saudacao = "Boa noite";
            }
            Console.WriteLine($"Hora Atual:|{horaAtual[0]}:{horaAtual[1]:00}| {saudacao}, {nome}!");
        }
    }
}