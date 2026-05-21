using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class ContaCorrente
    {
        public int Numero { get; set; }

        private decimal Saldo { get; set; }


        public void Depositar(decimal valor)
        {
            Saldo += valor;
        }
        public void Sacar(decimal valor)
        {
            Saldo -= valor;
        }

        public void MostraSaldo()
        {
            Console.WriteLine($"O seu saldo é R${Saldo}");
        }
    }
}