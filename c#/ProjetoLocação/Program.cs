// Projeto 12 - Locação (Final)
// Aluno: João Gabriel da Silva
//
// Enunciado: empresa de locação de equipamentos com tipos (valor de diária),
// itens com patrimônio e indicação de avaria, contratos de locação, liberação
// dos itens em pilha e devolução com cobrança do valor devido.
// Interface: Console Application.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Locacao
{
    class Program
    {
        static Locadora locadora = new Locadora();

        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch (IOException)
            {
                // sem console disponível: segue com a codificação padrão
            }

            int opcao;
            do
            {
                MostrarMenu();
                opcao = LerInt("Opção: ");
                Console.WriteLine();

                switch (opcao)
                {
                    case 1: CadastrarTipo(); break;
                    case 2: ConsultarTipos(); break;
                    case 3: CadastrarEquipamento(); break;
                    case 4: RegistrarContrato(); break;
                    case 5: ConsultarContratos(); break;
                    case 6: LiberarContrato(); break;
                    case 7: ConsultarLiberados(); break;
                    case 8: DevolverEquipamentos(); break;
                    case 0: break;
                    default: Console.WriteLine("Opção inválida."); break;
                }

                if (opcao != 0)
                {
                    Console.WriteLine();
                    Console.Write("Pressione ENTER para continuar...");
                    Console.ReadLine();
                }
            } while (opcao != 0);
        }

        static void MostrarMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== LOCADORA DE EQUIPAMENTOS =====");
            Console.WriteLine("1 - Cadastrar tipo de equipamento");
            Console.WriteLine("2 - Consultar tipos de equipamento (com os itens)");
            Console.WriteLine("3 - Cadastrar equipamento (item de um tipo)");
            Console.WriteLine("4 - Registrar contrato de locação");
            Console.WriteLine("5 - Consultar contratos de locação");
            Console.WriteLine("6 - Liberar contrato de locação");
            Console.WriteLine("7 - Consultar contratos liberados");
            Console.WriteLine("8 - Devolver equipamentos de contrato liberado");
            Console.WriteLine("0 - Sair");
        }

        // ---------- 1 ----------
        static void CadastrarTipo()
        {
            Console.WriteLine("--- Cadastrar tipo de equipamento ---");
            int codigo = LerInt("Código do tipo: ");
            if (locadora.BuscarTipo(codigo) != null)
            {
                Console.WriteLine("Já existe um tipo com esse código.");
                return;
            }
            string descricao = LerTexto("Descrição: ");
            decimal valor = LerDecimal("Valor da diária (R$): ");
            if (valor <= 0)
            {
                Console.WriteLine("O valor da diária deve ser maior que zero.");
                return;
            }
            locadora.CadastrarTipo(codigo, descricao, valor);
            Console.WriteLine("Tipo cadastrado com sucesso.");
        }

        // ---------- 2 ----------
        static void ConsultarTipos()
        {
            Console.WriteLine("--- Tipos de equipamento ---");
            if (locadora.Tipos.Count == 0)
            {
                Console.WriteLine("Nenhum tipo cadastrado.");
                return;
            }

            foreach (TipoEquipamento t in locadora.Tipos)
            {
                Console.WriteLine();
                Console.WriteLine("[" + t.Codigo + "] " + t.Descricao + " - R$ " + t.ValorDiaria.ToString("N2")
                    + " por dia - " + t.Itens.Count + " item(ns), " + t.QuantidadeDisponivel + " disponível(is)");

                if (t.Itens.Count == 0)
                {
                    Console.WriteLine("    (nenhum item cadastrado)");
                    continue;
                }

                foreach (Equipamento e in t.Itens)
                {
                    Console.WriteLine("    Patrimônio " + e.Patrimonio + " - " + t.Situacao(e));
                }

                if (t.QuantidadeDisponivel > 0)
                {
                    StringBuilder fila = new StringBuilder();
                    foreach (Equipamento e in t.Disponiveis)
                    {
                        if (fila.Length > 0)
                        {
                            fila.Append(" > ");
                        }
                        fila.Append(e.Patrimonio);
                    }
                    Console.WriteLine("    Próximos a sair: " + fila.ToString());
                }
            }
        }

        // ---------- 3 ----------
        static void CadastrarEquipamento()
        {
            Console.WriteLine("--- Cadastrar equipamento ---");
            if (locadora.Tipos.Count == 0)
            {
                Console.WriteLine("Cadastre um tipo de equipamento primeiro.");
                return;
            }

            ListarTiposResumo();
            int codigo = LerInt("Código do tipo: ");
            TipoEquipamento tipo = locadora.BuscarTipo(codigo);
            if (tipo == null)
            {
                Console.WriteLine("Tipo não encontrado.");
                return;
            }

            int patrimonio = LerInt("Número do patrimônio: ");
            if (patrimonio <= 0)
            {
                Console.WriteLine("O patrimônio deve ser maior que zero.");
                return;
            }
            if (locadora.BuscarEquipamento(patrimonio) != null)
            {
                Console.WriteLine("Já existe um equipamento com esse patrimônio.");
                return;
            }

            bool avariado = LerSimNao("O equipamento está avariado? (S/N): ");
            tipo.CadastrarItem(patrimonio, avariado);
            Console.WriteLine("Equipamento cadastrado em '" + tipo.Descricao + "'.");
            if (avariado)
            {
                Console.WriteLine("Atenção: item avariado não poderá ser locado.");
            }
        }

        // ---------- 4 ----------
        static void RegistrarContrato()
        {
            Console.WriteLine("--- Registrar contrato de locação ---");
            if (locadora.Tipos.Count == 0)
            {
                Console.WriteLine("Não há tipos de equipamento cadastrados.");
                return;
            }

            DateTime saida = LerData("Data de saída (dd/mm/aaaa): ");
            DateTime retorno = LerData("Data de retorno (dd/mm/aaaa): ");
            if (retorno < saida)
            {
                Console.WriteLine("A data de retorno não pode ser anterior à data de saída.");
                return;
            }

            Contrato contrato = new Contrato(locadora.ProximoNumero, saida, retorno);

            Console.WriteLine();
            ListarTiposResumo();
            while (true)
            {
                int codigo = LerInt("Código do tipo (0 para concluir): ");
                if (codigo == 0)
                {
                    break;
                }

                TipoEquipamento tipo = locadora.BuscarTipo(codigo);
                if (tipo == null)
                {
                    Console.WriteLine("Tipo não encontrado.");
                    continue;
                }

                int quantidade = LerInt("Quantidade: ");
                if (quantidade <= 0)
                {
                    Console.WriteLine("A quantidade deve ser maior que zero.");
                    continue;
                }

                contrato.AdicionarItem(tipo, quantidade);
                Console.WriteLine("Adicionado: " + quantidade + " x " + tipo.Descricao);
            }

            if (contrato.Itens.Count == 0)
            {
                Console.WriteLine("Contrato cancelado: nenhum equipamento foi informado.");
                return;
            }

            locadora.AdicionarContrato(contrato);
            Console.WriteLine();
            Console.WriteLine("Contrato nº " + contrato.Numero + " registrado.");
            Console.WriteLine("Valor previsto: R$ " + contrato.ValorTotal.ToString("N2")
                + " (" + contrato.Dias + " dia(s))");
        }

        // ---------- 5 ----------
        static void ConsultarContratos()
        {
            Console.WriteLine("--- Contratos de locação (aguardando liberação) ---");
            List<Contrato> lista = locadora.ContratosPendentes();
            if (lista.Count == 0)
            {
                Console.WriteLine("Nenhum contrato aguardando liberação.");
                return;
            }

            foreach (Contrato c in lista)
            {
                ImprimirContrato(c);
            }
        }

        // ---------- 6 ----------
        static void LiberarContrato()
        {
            Console.WriteLine("--- Liberar contrato de locação ---");
            List<Contrato> pendentes = locadora.ContratosPendentes();
            if (pendentes.Count == 0)
            {
                Console.WriteLine("Nenhum contrato aguardando liberação.");
                return;
            }

            ListarNumeros(pendentes);
            int numero = LerInt("Número do contrato: ");
            Contrato c = locadora.BuscarContrato(numero);
            if (c == null)
            {
                Console.WriteLine("Contrato não encontrado.");
                return;
            }
            if (c.Liberado)
            {
                Console.WriteLine("Esse contrato já foi liberado.");
                return;
            }

            string erro;
            if (!locadora.Liberar(c, out erro))
            {
                Console.WriteLine(erro);
                Console.WriteLine("O contrato não foi liberado.");
                return;
            }

            Console.WriteLine("Contrato nº " + c.Numero + " liberado. Itens entregues ao cliente:");
            foreach (Equipamento e in c.ItensLiberados)
            {
                Console.WriteLine("  " + e);
            }
        }

        // ---------- 7 ----------
        static void ConsultarLiberados()
        {
            Console.WriteLine("--- Contratos liberados ---");
            List<Contrato> lista = locadora.ContratosLiberados();
            if (lista.Count == 0)
            {
                Console.WriteLine("Nenhum contrato liberado.");
                return;
            }

            foreach (Contrato c in lista)
            {
                ImprimirContrato(c);
                Console.WriteLine("    Itens com o cliente (ordem de devolução):");
                foreach (Equipamento e in c.ItensLiberados)
                {
                    Console.WriteLine("      " + e);
                }
            }
        }

        // ---------- 8 ----------
        static void DevolverEquipamentos()
        {
            Console.WriteLine("--- Devolver equipamentos ---");
            List<Contrato> liberados = locadora.ContratosLiberados();
            if (liberados.Count == 0)
            {
                Console.WriteLine("Nenhum contrato liberado.");
                return;
            }

            ListarNumeros(liberados);
            int numero = LerInt("Número do contrato: ");
            Contrato c = locadora.BuscarContrato(numero);
            if (c == null || !c.Liberado)
            {
                Console.WriteLine("Contrato liberado não encontrado.");
                return;
            }

            Console.WriteLine("Informe a situação de cada item, na ordem em que saíram do estoque.");
            int avariados = 0;
            while (c.ItensLiberados.Count > 0)
            {
                Equipamento proximo = c.ItensLiberados.Peek();
                bool avariado = LerSimNao(proximo + " voltou avariado? (S/N): ");
                locadora.Devolver(c, avariado);
                if (avariado)
                {
                    avariados++;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Todos os itens do contrato nº " + c.Numero + " foram devolvidos.");
            if (avariados > 0)
            {
                Console.WriteLine(avariados + " item(ns) avariado(s) fora de circulação.");
            }
            Console.WriteLine("Valor devido: R$ " + c.ValorTotal.ToString("N2")
                + " (" + c.Dias + " dia(s))");

            locadora.EncerrarContrato(c);
            Console.WriteLine("Contrato encerrado e removido dos controles.");
        }

        // ---------- apoio de tela ----------
        static void ListarTiposResumo()
        {
            Console.WriteLine("Tipos disponíveis:");
            foreach (TipoEquipamento t in locadora.Tipos)
            {
                Console.WriteLine("  " + t.Codigo + " - " + t.Descricao + " (R$ " + t.ValorDiaria.ToString("N2")
                    + "/dia, " + t.QuantidadeDisponivel + " disponível(is))");
            }
        }

        static void ListarNumeros(List<Contrato> lista)
        {
            StringBuilder sb = new StringBuilder();
            foreach (Contrato c in lista)
            {
                if (sb.Length > 0)
                {
                    sb.Append(", ");
                }
                sb.Append(c.Numero);
            }
            Console.WriteLine("Contratos: " + sb.ToString());
        }

        static void ImprimirContrato(Contrato c)
        {
            Console.WriteLine();
            Console.WriteLine("Contrato nº " + c.Numero + " - saída " + c.DataSaida.ToString("dd/MM/yyyy")
                + " - retorno " + c.DataRetorno.ToString("dd/MM/yyyy") + " (" + c.Dias + " dia(s))");
            foreach (ItemContrato ic in c.Itens)
            {
                Console.WriteLine("    " + ic.Quantidade + " x " + ic.Tipo.Descricao
                    + " (R$ " + ic.Tipo.ValorDiaria.ToString("N2") + "/dia)");
            }
            Console.WriteLine("    Valor previsto: R$ " + c.ValorTotal.ToString("N2"));
        }

        // ---------- leitura de dados ----------
        static string LerTexto(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string s = Console.ReadLine();
                if (s == null)
                {
                    Environment.Exit(0); // entrada encerrada
                }
                s = s.Trim();
                if (s.Length > 0)
                {
                    return s;
                }
                Console.WriteLine("Informe um valor.");
            }
        }

        static int LerInt(string mensagem)
        {
            while (true)
            {
                int n;
                if (int.TryParse(LerTexto(mensagem), out n))
                {
                    return n;
                }
                Console.WriteLine("Número inteiro inválido.");
            }
        }

        static decimal LerDecimal(string mensagem)
        {
            while (true)
            {
                // aceita "12,50" ou "12.50"
                string s = LerTexto(mensagem).Replace(',', '.');
                decimal d;
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out d))
                {
                    return d;
                }
                Console.WriteLine("Valor inválido.");
            }
        }

        static DateTime LerData(string mensagem)
        {
            while (true)
            {
                DateTime d;
                if (DateTime.TryParseExact(LerTexto(mensagem), "dd/MM/yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out d))
                {
                    return d;
                }
                Console.WriteLine("Data inválida. Use o formato dd/mm/aaaa.");
            }
        }

        static bool LerSimNao(string mensagem)
        {
            while (true)
            {
                string s = LerTexto(mensagem).ToUpper();
                if (s == "S")
                {
                    return true;
                }
                if (s == "N")
                {
                    return false;
                }
                Console.WriteLine("Responda S ou N.");
            }
        }
    }
}
