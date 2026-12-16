using System;
using System.Globalization;

namespace Exercicio05_VendaProduto
{
    class VendaProduto
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------|VENDAS|-------");
            Console.WriteLine("COD | QUANT | VALOR UNIT. ");
            string[] produto1 = Console.ReadLine().Split(' ');
            Console.WriteLine("COD | QUANT | VALOR UNIT. ");
            string[] produto2 = Console.ReadLine().Split(' ');
            double valorTotalProdutos = (int.Parse(produto1[1]) * double.Parse(produto1[2],CultureInfo.InvariantCulture)) + (int.Parse(produto2[1]) * double.Parse(produto2[2],CultureInfo.InvariantCulture));
            Console.WriteLine($"Valor total a pagar: R$ {valorTotalProdutos.ToString("F2",CultureInfo.InvariantCulture)}");
        }
    }
}