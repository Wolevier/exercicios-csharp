using System;
using System.Globalization;

namespace Exericio04_CalcularSalario
{
    class CalculadoraSalario
    {
        static void Main(string[] args) {
            Console.WriteLine("***|CALCULADORA DE SÁLARIO|***\n\n");
            Console.Write("Insira o nome completo do funcionário: ");
            string nomeCompleto = Console.ReadLine();
            Console.Write("Insira o número do crachá do funcionário: ");
            int numeroCracha = int.Parse(Console.ReadLine());
            Console.Write("Insira o número de horas trabalhadas: ");
            double horasTrabalhadas = double.Parse(Console.ReadLine());
            Console.Write("Insira o valor da hora do funcionário (Caso Decimal, usar vírgula): ");
            double valorHora = double.Parse(Console.ReadLine());
            double salario = horasTrabalhadas * valorHora;
            Console.WriteLine($"\n\nNome: {nomeCompleto}\nCrachá: {numeroCracha}\nSalário:R${salario.ToString("F2")}");
        }
    }
}