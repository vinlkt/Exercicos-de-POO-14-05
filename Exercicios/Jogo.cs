using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Jogo
    {
        public string Nome{ get; set; }
        public string Plataforma { get; set; }
        public double Pontuacao { get; set; }

        public void Jogar()
        {
            Console.WriteLine("O jogo começou!");   
        }
        public void SalvarProgresso()
        {
            Console.WriteLine($"A sua pontuação foi de {Pontuacao} pontos.");
        }
        public void MostrarPontuacao()
        {
            Console.WriteLine($"A sua pontuação foi de {Pontuacao} pontos.");

        }
    }
}