/// INSTANCIAR CLASSE PEDIDO E DENTRO DO PEDIDO COLOQUE O ID, DATA, ID DO CLIENTE, NOME DO CLIENTE E CNPJ DO CLIENTE

using System;
using Aula03.Models;
using System.Collections.Generic;


Pedido pedido = new Pedido();

// CABEÇALHO
pedido.id = 10;
pedido.Data = DateTime.Now;

// CLIENTE
pedido.Cliente.Id = 10;
pedido.Cliente.Nome = "Yuri";
pedido.Cliente.CNPJ = "0101010101";

// ITENS DO PEDIDO
PedidoItem item = new PedidoItem();
item.Id = 1;
item.Quantidade = 10;
item.Preco = 10.45;
pedido.PedidoItens.Add(item);

pedido.PedidoItens.Add(new PedidoItem
{
    Id = 2,
    Preco = 9.36,
    Quantidade = 12,
});

pedido.Print();

Console.ReadKey();