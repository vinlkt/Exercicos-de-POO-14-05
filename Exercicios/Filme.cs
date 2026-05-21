using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Filme
    {
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public double Duracao { get; set; }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Informações do Filme");
            Console.WriteLine($"O nome do filme é {Titulo}, o genêro dele é {Genero} e a duração dele é {Duracao} horas.");
        }

        public void IniciarFilme()
        {
            Console.WriteLine($"O filme {Titulo} vai começar agora!");
        }
    }
}