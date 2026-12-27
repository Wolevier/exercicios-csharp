using System;
using System.Globalization;

namespace Exercicio08_PedidoLanchonete
{
    class Program
    {
        static void Main(string[] args)
        {
            string item = "";
            double preco = 0.00;
            Console.WriteLine("---------- | PEDIDO DE LANCHE | -----------\n");
            Console.WriteLine("|CODIGO          DESCRIÇÃO       PREÇO\n" +
                                 "   1          Cachorro Quente    R$ 4.00\n" +
                                 "   2          X-Salada           R$ 4.50\n" +
                                 "   3          X-Bacon            R$ 5.00\n" +
                                 "   4          Torrada Simples    R$ 2.00\n" +
                                 "   5          Refrigerante       R$ 1.50\n" +
                                 "-------------------------------------------");
            Console.Write("Insira o código do item: ");
            int codigoItem = int.Parse(Console.ReadLine());
            Console.Write("Insira a quantidade: ");
            int quantItem = int.Parse(Console.ReadLine());

            switch (codigoItem)
            {
                case 1:
                    preco = 4.00 * quantItem;
                    item = "Cachorro Quente";
                    break;
                case 2:
                    preco = 4.50 * quantItem;
                    item = "X-Salada";
                    break;
                case 3:
                    preco = 5.00 * quantItem;
                    item = "X-Bacon";
                    break;
                case 4:
                    preco = 2.00 * quantItem;
                    item = "Torrada simples";
                    break;
                case 5:
                    preco = 1.50 * quantItem;
                    item = "Refrigerante";
                    break;
                default:
                    Console.WriteLine("O código inserido é inválido!");
                    return;
            }


            Console.WriteLine("\n-------------------------------------------" +
                "\n|CODIGO          DESCRIÇÃO          PREÇO\n" +
                                 $"     {codigoItem}           {item}      R$  {preco.ToString("F2",CultureInfo.InvariantCulture)}\n" +
                            "-------------------------------------------");
        }
    }
}