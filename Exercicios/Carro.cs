using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Carro
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int VelocidadeAtual { get; set; }

        public void Acelerar()
        {
            Console.WriteLine("O carro deu partida e está acelerando.");
        }

        public void Frear()
        {
            if(VelocidadeAtual >= 100)
            {
                VelocidadeAtual -= 30;
                Console.WriteLine("O carro está freiando! Pois passou de 100Km.");
            }
        }

        public void ExibirVelocidade()
        {
            Console.WriteLine($"A velocidade atual é de {VelocidadeAtual}Km.");
        }
    }
}