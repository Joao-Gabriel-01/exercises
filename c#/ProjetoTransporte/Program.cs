using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ProjetoTransporte
{
    internal class Program
    {
        private static readonly Transportadora transportadora = new Transportadora();

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            CarregarDadosIniciais();

            try
            {
                int opcao;
                do
                {
                    ExibirMenu();
                    opcao = LerInteiro("Opção: ");
                    Console.WriteLine();

                    try
                    {
                        ExecutarOpcao(opcao);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine("Não foi possível concluir: " + ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine("Dados inválidos: " + ex.Message);
                    }

                    if (opcao != 0)
                    {
                        Console.WriteLine();
                        Console.Write("Pressione ENTER para continuar...");
                        Console.ReadLine();
                    }
                } while (opcao != 0);
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Entrada encerrada. Finalizando.");
            }
        }

        /// <summary>Estado atual da empresa: 8 vans (1 a 8) e a rota Congonhas - Guarulhos.</summary>
        private static void CarregarDadosIniciais()
        {
            transportadora.CadastrarGaragem("Congonhas");
            transportadora.CadastrarGaragem("Guarulhos");

            for (int i = 0; i < 8; i++)
                transportadora.CadastrarVeiculo(15);
        }

        private static void ExibirMenu()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" TRANSPORTE - FRETAMENTO ENTRE AEROPORTOS");
            Console.WriteLine(" Jornada: " + (transportadora.JornadaIniciada ? "INICIADA" : "ENCERRADA"));
            Console.WriteLine("==========================================");
            Console.WriteLine(" 0 - Finalizar");
            Console.WriteLine(" 1 - Cadastrar veículo");
            Console.WriteLine(" 2 - Cadastrar garagem");
            Console.WriteLine(" 3 - Iniciar jornada");
            Console.WriteLine(" 4 - Encerrar jornada");
            Console.WriteLine(" 5 - Liberar viagem (origem -> destino)");
            Console.WriteLine(" 6 - Listar veículos de uma garagem");
            Console.WriteLine(" 7 - Quantidade de viagens (origem -> destino)");
            Console.WriteLine(" 8 - Listar viagens (origem -> destino)");
            Console.WriteLine(" 9 - Passageiros transportados (origem -> destino)");
            Console.WriteLine("------------------------------------------");
        }

        private static void ExecutarOpcao(int opcao)
        {
            switch (opcao)
            {
                case 0: Console.WriteLine("Sistema finalizado."); break;
                case 1: CadastrarVeiculo(); break;
                case 2: CadastrarGaragem(); break;
                case 3: IniciarJornada(); break;
                case 4: EncerrarJornada(); break;
                case 5: LiberarViagem(); break;
                case 6: ListarVeiculosDaGaragem(); break;
                case 7: QuantidadeDeViagens(); break;
                case 8: ListarViagens(); break;
                case 9: PassageirosTransportados(); break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }

        // ---------- Opções do menu ----------

        private static void CadastrarVeiculo()
        {
            int capacidade = LerInteiro("Capacidade de passageiros do novo veículo: ");
            Veiculo veiculo = transportadora.CadastrarVeiculo(capacidade);
            Console.WriteLine("Veículo cadastrado: " + veiculo + ".");
        }

        private static void CadastrarGaragem()
        {
            string nome = LerTexto("Nome da garagem (aeroporto): ");
            Garagem garagem = transportadora.CadastrarGaragem(nome);
            Console.WriteLine("Garagem \"" + garagem.Nome + "\" cadastrada.");
        }

        private static void IniciarJornada()
        {
            transportadora.IniciarJornada();
            Console.WriteLine("Jornada iniciada! Veículos distribuídos entre as garagens:");
            foreach (Garagem garagem in transportadora.Garagens)
            {
                string numeros = string.Join(", ", garagem.Veiculos.Select(v => v.Numero.ToString()));
                Console.WriteLine("  " + garagem.Nome + ": " + garagem.Quantidade
                    + " veículo(s) | ordem de saída: " + (numeros == "" ? "-" : numeros));
            }
        }

        private static void EncerrarJornada()
        {
            List<ResumoVeiculo> resumo = transportadora.EncerrarJornada();

            Console.WriteLine("Jornada encerrada. Passageiros transportados por veículo:");
            Console.WriteLine();
            Console.WriteLine("{0,-10}{1,10}{2,14}", "Veículo", "Viagens", "Passageiros");
            foreach (ResumoVeiculo r in resumo)
                Console.WriteLine("{0,-10}{1,10}{2,14}", "Van " + r.Veiculo.Numero, r.Viagens, r.Passageiros);

            Console.WriteLine();
            Console.WriteLine("Total: " + resumo.Sum(r => r.Viagens) + " viagem(ns), "
                + resumo.Sum(r => r.Passageiros) + " passageiro(s).");
            Console.WriteLine("As ocorrências das viagens foram limpas.");
        }

        private static void LiberarViagem()
        {
            Garagem origem, destino;
            LerOrigemEDestino(out origem, out destino);

            Viagem viagem = transportadora.LiberarViagem(origem, destino);
            Console.WriteLine();
            Console.WriteLine("Van " + viagem.Veiculo.Numero + " saiu de " + origem.Nome + " com "
                + viagem.Passageiros + " passageiro(s) e estacionou em " + destino.Nome + ".");
        }

        private static void ListarVeiculosDaGaragem()
        {
            ListarOpcoesDeGaragem();
            Garagem garagem = LerGaragem("Garagem: ");

            Console.WriteLine();
            Console.WriteLine("Garagem " + garagem.Nome + ": " + garagem.Quantidade
                + " veículo(s) | potencial de transporte: " + garagem.PotencialTransporte + " passageiro(s)");

            if (garagem.EstaVazia)
            {
                Console.WriteLine("  (garagem vazia)");
                if (!transportadora.JornadaIniciada)
                    Console.WriteLine("  Os veículos só são distribuídos entre as garagens ao iniciar a jornada.");
                return;
            }

            int posicao = 1;
            foreach (Veiculo veiculo in garagem.Veiculos)
            {
                Console.WriteLine("  " + posicao + "º a sair: " + veiculo);
                posicao++;
            }
        }

        private static void QuantidadeDeViagens()
        {
            Garagem origem, destino;
            LerOrigemEDestino(out origem, out destino);

            Console.WriteLine();
            Console.WriteLine("Viagens de " + origem.Nome + " para " + destino.Nome + ": "
                + transportadora.QuantidadeDeViagens(origem, destino));
        }

        private static void ListarViagens()
        {
            Garagem origem, destino;
            LerOrigemEDestino(out origem, out destino);

            List<Viagem> viagens = transportadora.ListarViagens(origem, destino);

            Console.WriteLine();
            Console.WriteLine("Viagens de " + origem.Nome + " para " + destino.Nome + ":");
            if (viagens.Count == 0)
            {
                Console.WriteLine("  (nenhuma viagem efetuada)");
                return;
            }

            foreach (Viagem viagem in viagens)
                Console.WriteLine("  " + viagem);
        }

        private static void PassageirosTransportados()
        {
            Garagem origem, destino;
            LerOrigemEDestino(out origem, out destino);

            Console.WriteLine();
            Console.WriteLine("Passageiros transportados de " + origem.Nome + " para " + destino.Nome + ": "
                + transportadora.PassageirosTransportados(origem, destino));
        }

        // ---------- Leitura de dados ----------

        private static void ListarOpcoesDeGaragem()
        {
            if (transportadora.Garagens.Count == 0)
                throw new InvalidOperationException("Nenhuma garagem cadastrada.");

            Console.WriteLine("Garagens:");
            for (int i = 0; i < transportadora.Garagens.Count; i++)
                Console.WriteLine("  " + (i + 1) + " - " + transportadora.Garagens[i].Nome);
        }

        private static Garagem LerGaragem(string mensagem)
        {
            while (true)
            {
                int numero = LerInteiro(mensagem);
                if (numero >= 1 && numero <= transportadora.Garagens.Count)
                    return transportadora.Garagens[numero - 1];

                Console.WriteLine("Garagem inexistente. Escolha um dos números listados.");
            }
        }

        private static void LerOrigemEDestino(out Garagem origem, out Garagem destino)
        {
            ListarOpcoesDeGaragem();
            origem = LerGaragem("Origem: ");
            destino = LerGaragem("Destino: ");

            if (origem == destino)
                throw new ArgumentException("Origem e destino devem ser garagens diferentes.");
        }

        private static int LerInteiro(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string linha = Console.ReadLine();
                if (linha == null)
                    throw new EndOfStreamException();

                int valor;
                if (int.TryParse(linha.Trim(), out valor))
                    return valor;

                Console.WriteLine("Valor inválido. Digite um número inteiro.");
            }
        }

        private static string LerTexto(string mensagem)
        {
            Console.Write(mensagem);
            string linha = Console.ReadLine();
            if (linha == null)
                throw new EndOfStreamException();

            return linha.Trim();
        }
    }
}
