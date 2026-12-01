using System;

namespace Exercicio02
{
    class Produto
    {
        public double preco; //atributo
        public string nome; //atributo
    }

    class Pedido
    {
        public double quantidade;
        public Produto produto;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Pedido pedido = new Pedido();
            Produto produto1 = new Produto();

            produto1.nome = "banana";
            produto1.preco = 10;
            pedido.produto = produto1;
            pedido.quantidade = 2;
            double pt = pedido.produto.preco * pedido.quantidade;

            Console.WriteLine($"O nome do produto é: {pedido.produto.nome}");
            Console.WriteLine($"A quantidade é: {pedido.quantidade}");
            Console.WriteLine($"Preço total da compra é: {pt}");
        }
    }
}
