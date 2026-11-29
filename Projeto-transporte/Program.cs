
using System;

namespace Projeto_transporte
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empresa empresa = new Empresa();
            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n========== MENU ==========");
                Console.WriteLine("0 - Finalizar programa");
                Console.WriteLine("1 - Cadastrar veículo");
                Console.WriteLine("2 - Cadastrar garagem");
                Console.WriteLine("3 - Iniciar jornada");
                Console.WriteLine("4 - Encerrar jornada");
                Console.WriteLine("5 - Liberar viagem");
                Console.WriteLine("6 - Listar veículos de uma garagem");
                Console.WriteLine("7 - Consultar quantidade de viagens");
                Console.WriteLine("8 - Listar viagens");
                Console.WriteLine("9 - Consultar passageiros transportados");
                Console.WriteLine("==========================");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out int opcao))
                {
                    Console.WriteLine("Opção inválida!");
                    continue;
                }

                try
                {
                    switch (opcao)
                    {
                        case 0:
                            executando = false;
                            Console.WriteLine("Programa finalizado.");
                            break;

                        case 1:
                            Console.Write("Número do veículo: ");
                            int numero = int.Parse(Console.ReadLine());

                            Console.Write("Capacidade de passageiros: ");
                            int capacidade = int.Parse(Console.ReadLine());

                            empresa.adicionarVeiculo(
                                new Veiculos(numero, capacidade));

                            Console.WriteLine("Veículo cadastrado com sucesso!");
                            break;

                        case 2:
                            Console.Write("Descrição da garagem: ");
                            string descricao = Console.ReadLine();

                            Console.Write("Capacidade de veículos: ");
                            int capacidadeGaragem = int.Parse(Console.ReadLine());

                            empresa.adicionarGaragem(
                                new Garagem(capacidadeGaragem, descricao));

                            Console.WriteLine("Garagem cadastrada com sucesso!");
                            break;

                        case 3:
                            empresa.IniciarJornada();
                            break;

                        case 4:
                            empresa.EncerrarJornada();
                            break;

                        case 5:
                            Console.Write("Garagem de origem: ");
                            string nomeOrigem = Console.ReadLine();

                            Console.Write("Garagem de destino: ");
                            string nomeDestino = Console.ReadLine();

                            Garagem origem = empresa.BuscarGaragem(nomeOrigem);
                            Garagem destino = empresa.BuscarGaragem(nomeDestino);

                            empresa.LiberarViagem(origem, destino);
                            break;

                        case 6:
                            Console.Write("Nome da garagem: ");
                            string nomeGaragem = Console.ReadLine();

                            Garagem garagem = empresa.BuscarGaragem(nomeGaragem);

                            empresa.ListarVeiculosGaragem(garagem);
                            break;

                        case 7:
                        case 8:
                        case 9:
                            Console.Write("Garagem de origem: ");
                            string origemConsulta = Console.ReadLine();

                            Console.Write("Garagem de destino: ");
                            string destinoConsulta = Console.ReadLine();

                            Garagem garagemOrigem =
                                empresa.BuscarGaragem(origemConsulta);

                            Garagem garagemDestino =
                                empresa.BuscarGaragem(destinoConsulta);

                            if (opcao == 7)
                            {
                                empresa.ConsultarQuantidadeViagens(
                                    garagemOrigem, garagemDestino);
                            }
                            else if (opcao == 8)
                            {
                                empresa.ConsultarViagens(
                                    garagemOrigem, garagemDestino);
                            }
                            else
                            {
                                empresa.ConsultarPassageiros(
                                    garagemOrigem, garagemDestino);
                            }
                            break;

                        default:
                            Console.WriteLine("Opção inválida!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro: {ex.Message}");
                }
            }
        }
    }
}
