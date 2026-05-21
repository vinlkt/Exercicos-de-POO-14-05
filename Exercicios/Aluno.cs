using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Aluno
    {
        public string Nome { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }

        public double CalcularMedia()
        {
            return (Nota1 + Nota2) / 2;
        }

        public void AprovadoOuReprovado()
        {
            if(CalcularMedia() > 7)
            {
                Console.WriteLine($"O aluno {Nome} está aprovado!");
            }
            else
            {
                Console.WriteLine($"O aluno {Nome} foi reprovado!");
            }
        }
    }
}