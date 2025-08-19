using System.Collections.Generic;
using System;

namespace Aula03.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CNPJ { get; set; }

        public void Print()
        {
            Console.WriteLine();
            Console.WriteLine("Cliente");
            Console.WriteLine("-------");
            Console.WriteLine(Id);
            Console.WriteLine(Nome);
            Console.WriteLine(CNPJ);
        }
    }
}