using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Animal
    {
        public string Nome { get; set; }
        public string Especie { get; set; }
        public string Nome2 { get; set; }
        public string Especie2 { get; set; }

        public void Som()
        {
            Console.WriteLine($"Primeiro animal: {Nome}. Especie: {Especie}.");
            Console.WriteLine($"Segundo animal: Nome: {Nome2}. Especie: {Especie2}.");
        }
    }
}