
using System;
using System.Collections.Generic;

namespace Projeto_transporte
{
    internal class Empresa
    {
        private List<Garagem> garagens;
        private List<Viagem> viagens;
        private List<Veiculos> veiculos;
        private bool jornadaAtiva;

        public Empresa()
        {
            garagens = new List<Garagem>();
            viagens = new List<Viagem>();
            veiculos = new List<Veiculos>();
            jornadaAtiva = false;
        }

        // CADASTROS

        public void adicionarGaragem(Garagem garagem)
        {
            if (jornadaAtiva)
                throw new InvalidOperationException("Não é possível cadastrar durante a jornada.");

            if (garagem == null)
                throw new ArgumentNullException(nameof(garagem));

            garagens.Add(garagem);
        }

        public void adicionarVeiculo(Veiculos veiculo)
        {
            if (jornadaAtiva)
                throw new InvalidOperationException("Não é possível cadastrar durante a jornada.");

            if (veiculo == null)
                throw new ArgumentNullException(nameof(veiculo));

            foreach (Veiculos atual in veiculos)
            {
                if (atual.getNum() == veiculo.getNum())
                    throw new InvalidOperationException("Número de veículo já cadastrado.");
            }

            veiculos.Add(veiculo);
        }

        // BUSCAR GARAGEM

        public Garagem BuscarGaragem(string descricao)
        {
            foreach (Garagem garagem in garagens)
            {
                if (garagem.getDescricao().Equals(
                    descricao, StringComparison.OrdinalIgnoreCase))
                    return garagem;
            }

            return null;
        }

        // DISTRIBUIR VEÍCULOS

        public void DistribuirVeiculo()
        {
            if (garagens.Count < 2)
                throw new InvalidOperationException("Cadastre pelo menos duas garagens.");

            if (veiculos.Count == 0)
                throw new InvalidOperationException("Cadastre pelo menos um veículo.");

            int[] distribuicao = new int[garagens.Count];

            for (int i = 0; i < veiculos.Count; i++)
                distribuicao[i % garagens.Count]++;

            for (int i = 0; i < garagens.Count; i++)
            {
                if (distribuicao[i] > garagens[i].getCapacidade())
                    throw new InvalidOperationException(
                        $"A garagem {garagens[i].getDescricao()} não possui espaço suficiente.");
            }

            // Recolhe os veículos da jornada anterior.
            foreach (Garagem garagem in garagens)
            {
                while (garagem.getQuantidadeVeiculos() > 0)
                    garagem.RetirarVeiculo();
            }

            for (int i = 0; i < veiculos.Count; i++)
            {
                int indiceGaragem = i % garagens.Count;

                if (!garagens[indiceGaragem].EstacionarVeiculo(veiculos[i]))
                    throw new InvalidOperationException("Falha ao estacionar veículo.");
            }
        }

        // INICIAR JORNADA

        public void IniciarJornada()
        {
            if (jornadaAtiva)
                throw new InvalidOperationException("A jornada já está ativa.");

            DistribuirVeiculo();
            viagens.Clear();
            jornadaAtiva = true;

            Console.WriteLine("Jornada iniciada com sucesso!");
        }

        // ENCERRAR JORNADA

        public void EncerrarJornada()
        {
            if (!jornadaAtiva)
                throw new InvalidOperationException("Não existe jornada ativa.");

            Console.WriteLine("\n===== RELATÓRIO DA JORNADA =====");

            foreach (Veiculos veiculo in veiculos)
            {
                int passageiros = 0;
                int quantidadeViagens = 0;

                foreach (Viagem viagem in viagens)
                {
                    if (viagem.getVeiculoUtilizado() == veiculo)
                    {
                        passageiros += viagem.getQuantidadePassageiros();
                        quantidadeViagens++;
                    }
                }

                Console.WriteLine(
                    $"Veículo {veiculo.getNum()} | Viagens: {quantidadeViagens} | Passageiros: {passageiros}");
            }

            viagens.Clear();
            jornadaAtiva = false;

            Console.WriteLine("Jornada encerrada!");
        }

        // LIBERAR VIAGEM

        public void LiberarViagem(Garagem origem, Garagem destino)
        {
            if (!jornadaAtiva)
                throw new InvalidOperationException("Inicie a jornada antes de liberar viagens.");

            if (origem == null || destino == null)
                throw new InvalidOperationException("Garagem não encontrada.");

            if (origem == destino)
                throw new InvalidOperationException("Origem e destino devem ser diferentes.");

            if (!garagens.Contains(origem) || !garagens.Contains(destino))
                throw new InvalidOperationException("Garagem não cadastrada na empresa.");

            if (origem.getQuantidadeVeiculos() == 0)
                throw new InvalidOperationException("Não existem veículos disponíveis na origem.");

            if (destino.getQuantidadeVeiculos() >= destino.getCapacidade())
                throw new InvalidOperationException("A garagem de destino está cheia.");

            Veiculos veiculo = origem.RetirarVeiculo();

            if (veiculo == null)
                throw new InvalidOperationException("Não foi possível retirar o veículo.");

            destino.EstacionarVeiculo(veiculo);

            viagens.Add(new Viagem(
                veiculo,
                origem,
                destino,
                veiculo.getCapacidade()
            ));

            Console.WriteLine(
                $"Viagem realizada! Veículo {veiculo.getNum()} transportou {veiculo.getCapacidade()} passageiros.");
        }

        // LISTAR VEÍCULOS DA GARAGEM

        public void ListarVeiculosGaragem(Garagem garagem)
        {
            if (garagem == null || !garagens.Contains(garagem))
                throw new InvalidOperationException("Garagem não encontrada.");

            garagem.ListarVeiculos();
        }

        // QUANTIDADE DE VIAGENS

        public void ConsultarQuantidadeViagens(Garagem origem, Garagem destino)
        {
            ValidarGaragens(origem, destino);

            int quantidade = 0;

            foreach (Viagem viagem in viagens)
            {
                if (viagem.getOrigem() == origem &&
                    viagem.getDestino() == destino)
                {
                    quantidade++;
                }
            }

            Console.WriteLine($"Quantidade de viagens: {quantidade}");
        }

        // LISTAR VIAGENS

        public void ConsultarViagens(Garagem origem, Garagem destino)
        {
            ValidarGaragens(origem, destino);

            int quantidade = 0;

            Console.WriteLine("\n===== HISTÓRICO DE VIAGENS =====");

            foreach (Viagem viagem in viagens)
            {
                if (viagem.getOrigem() == origem &&
                    viagem.getDestino() == destino)
                {
                    Console.WriteLine(
                        $"Veículo: {viagem.getVeiculoUtilizado().getNum()} | " +
                        $"Passageiros: {viagem.getQuantidadePassageiros()}");

                    quantidade++;
                }
            }

            if (quantidade == 0)
                Console.WriteLine("Nenhuma viagem encontrada.");
        }

        // PASSAGEIROS TRANSPORTADOS

        public void ConsultarPassageiros(Garagem origem, Garagem destino)
        {
            ValidarGaragens(origem, destino);

            int passageiros = 0;

            foreach (Viagem viagem in viagens)
            {
                if (viagem.getOrigem() == origem &&
                    viagem.getDestino() == destino)
                {
                    passageiros += viagem.getQuantidadePassageiros();
                }
            }

            Console.WriteLine($"Total de passageiros transportados: {passageiros}");
        }

        // VALIDAÇÃO DAS GARAGENS

        private void ValidarGaragens(Garagem origem, Garagem destino)
        {
            if (origem == null || destino == null)
                throw new InvalidOperationException("Garagem não encontrada.");

            if (!garagens.Contains(origem) || !garagens.Contains(destino))
                throw new InvalidOperationException("Garagem não cadastrada.");
        }
    }
}
