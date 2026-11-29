using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_transporte
{
    internal class Viagem
    {
        private Veiculos veiculoUtilizado;
        private Garagem origem;
        private Garagem destino;
        private int quantidadePassageiros;

        public Viagem(Veiculos veiculoUtilizado, Garagem origem, Garagem destino, int quantidadePassageiros)
        {
            this.veiculoUtilizado = veiculoUtilizado;
            this.origem = origem;
            this.destino = destino;
            this.quantidadePassageiros = quantidadePassageiros;
        }

        public Veiculos getVeiculoUtilizado() { return veiculoUtilizado; }

        public Garagem getOrigem() { return origem; }

        public Garagem getDestino() { return destino; }

        public int getQuantidadePassageiros() { return quantidadePassageiros; } 
    }
}
