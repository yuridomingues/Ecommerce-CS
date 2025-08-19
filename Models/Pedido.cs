using System;
using System.Collections.Generic;

namespace Aula03.Models
{
    public class Pedido
    {
        public int id { get; set; }
        public DateTime Data { get; set; }
        public Cliente Cliente { get; set; } = new();
        public List<PedidoItem> PedidoItens { get; set; } = new();
        public void Print()
        {
            Console.WriteLine("Pedido");
            Console.WriteLine("-------");
            Console.WriteLine(id);
            Console.WriteLine(Data);
            Cliente.Print();

            foreach (PedidoItem pi in PedidoItens)
            {
                pi.Print();
            }
        }
    }
}