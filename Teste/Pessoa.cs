using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public Pessoa(string nome , int Idade)
        {
            Nome = nome;
            Idade = Idade;
        }

        public void Apresentar()
        {
            Console.WriteLine($"Olá meu nome é {Nome} e eu tenho {Idade} anos!");
        }
    }
}