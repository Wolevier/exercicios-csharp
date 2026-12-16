using System;
using System.Globalization;
using System.Threading.Channels;

namespace Exercicio05_VendaProduto
{
    class VendaProduto
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------|VENDAS|-------");
            Console.WriteLine("COD | QUANT | VALOR UNIT. ");
            string[] Produto1 = Console.ReadLine().Split(" ");
            Console.WriteLine("COD | QUANT | VALOR UNIT. ");
            string[] Produto2 = Console.ReadLine().Split(" ");
            double valorTotalProdutos = (double.Parse(Produto1[1]) * double.Parse(Produto1[2],CultureInfo.InvariantCulture)) + (double.Parse(Produto2[1]) * double.Parse(Produto2[2],CultureInfo.InvariantCulture));
            Console.WriteLine($"Valor total a pagar: R$ {valorTotalProdutos.ToString("F2")}");
        }
    }
}