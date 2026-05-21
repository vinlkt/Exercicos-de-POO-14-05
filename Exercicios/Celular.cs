using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Celular
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Bateria { get; set; }

        public void Ligar()
        {
            Console.WriteLine("O celular está ligado!");
        }

        public void Carregar()
        {
            if(Bateria > 50)
            {
            Console.WriteLine($"Como o celular está com {Bateria}% ele não precisa carregar");
            }
            else if(Bateria > 20)
            {
                Console.WriteLine("Fique atento na bateria!");
            }
            else
            {
                Console.WriteLine($"O celular precisa carregar, pois está com {Bateria}%");
            }
        }

        public void MostraStatus()
        {
            Console.WriteLine($"O status do celular é: Marca: {Marca}, modelo: {Modelo}, {Bateria}% de bateria e está ligado.");
        }
    }
}