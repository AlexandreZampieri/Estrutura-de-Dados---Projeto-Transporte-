using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_transporte
{
    internal class Veiculos
    {

        private int num;
        private int capacidade;

        public Veiculos(int num, int capacidade)
        {
            this.num = num;
            this.capacidade = capacidade;
        }
        public int getNum() { return num; }
        public int getCapacidade() { return capacidade; }
    }
}
