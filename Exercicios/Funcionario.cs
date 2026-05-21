using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05;

    public class Funcionario
    {
        public string Nome { get; set; }
        public double Salario { get; set; }

        public void AumentarSalarioPorcentagem(double porcentagem)
        {
            Salario += Salario * (porcentagem / 100);
        }

        public void ExibirDados()
        {
            Console.WriteLine($"Nome: {Nome}. Salário: {Salario}.");
        }
    }
