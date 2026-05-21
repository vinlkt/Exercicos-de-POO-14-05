using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_de_POO_14_05
{
    public class Pedido
    {
        public int Numero { get; set; }
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public double PrecoUnitario { get; set; }

        public double CalcularTotal()
        {
           return Quantidade * PrecoUnitario;
        }
    }
}