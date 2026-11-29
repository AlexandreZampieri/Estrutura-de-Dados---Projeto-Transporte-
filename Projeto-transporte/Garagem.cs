using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_transporte
{
    internal class Garagem
    {
        private int capacidade;
        private string descricao;
        private Stack<Veiculos> veiculos;

        public Garagem(int capacidade, string descricao)
        {
            this.capacidade = capacidade;
            this.descricao = descricao;
            veiculos = new Stack<Veiculos>();
        }

        public int getCapacidade() { return capacidade; }
        public string getDescricao() { return descricao; }
        public int getQuantidadeVeiculos()
        {
            return veiculos.Count;
        }

        public bool EstacionarVeiculo(Veiculos veiculo)
        {
            if (veiculos.Count < capacidade)
            {
                veiculos.Push(veiculo);
                return true;
            }

            return false;
        }

        public Veiculos RetirarVeiculo()
        {
            if (veiculos.Count > 0)
            {
                return veiculos.Pop();
            }
            else
            {
                Console.WriteLine("Garagem vazia! Não há veículos para retirar.");
                return null;
            }
        }

        public void ListarVeiculos()
        {
            int potencial = 0;
            if (veiculos.Count > 0)
            {
                Console.WriteLine($"Quantidade total de veiculos na garagem {veiculos.Count}");
                Console.WriteLine("Veículos na garagem:");
                foreach (Veiculos veiculo in veiculos)
                {
                    Console.WriteLine($"Número: {veiculo.getNum()}, Capacidade: {veiculo.getCapacidade()}");
                    potencial += veiculo.getCapacidade();
                }

                Console.WriteLine($"Potencial de transporte da garagem: {potencial} passageiros");
            }
            else
            {
                Console.WriteLine("Garagem vazia! Não há veículos para listar.");
            }
        }
    }
}
