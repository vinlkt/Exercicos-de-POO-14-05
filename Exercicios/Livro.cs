using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponivel { get; set; }

        public void Emprestar()
        {
            if(Disponivel == true)
            {
                Console.WriteLine("O livro pode ser emeprestado.");
            }
            else
            {
                Console.WriteLine("O livro não pode ser emprestado.");
            }
        }

        public void Devolver()
        {
            if(Disponivel == true)
            {
                Console.WriteLine("Agora precisa devolver o livro.");
                Disponivel = true;
            }
        }
    }
}