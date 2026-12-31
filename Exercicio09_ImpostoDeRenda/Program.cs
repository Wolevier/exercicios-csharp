using System;
using System.Globalization;

namespace Exercicio09_ImpostoDeRenda
{
    class Program
    {
        static void Main(string[] args)
        {
            double impostoRenda = 0.00;

            Console.WriteLine("########### | IMPOSTO DE RENDA | ###########");
            Console.Write("Insira o valor do salário: ");
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            if (salario <= 2000.00)
            {
                impostoRenda = 0.00;
            }
            else if (salario <= 3000.00)
            {
                impostoRenda = (salario - 2000.00) * 0.08;
            }
            else if (salario <= 4500.00)
            {
                impostoRenda = 1000.00 * 0.08;
                impostoRenda += (salario - 3000.00) * 0.18;
            }
            else
            {
                impostoRenda = (1000.00 * 0.08) + (1500.00 * 0.18);
                impostoRenda += (salario - 4500.00) * 0.28;
            }
            if (impostoRenda == 0.00)
            {
                Console.WriteLine("Isento");
            }
            else
            {
                Console.WriteLine($"O salário: {salario.ToString("F2", CultureInfo.InvariantCulture)} deve pagar R$ {impostoRenda.ToString("F2", CultureInfo.InvariantCulture)} de Imposto de Renda.");
            }

        }
     }
   }