using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoTransporte
{
    /// <summary>
    /// Controla a frota, as garagens e as viagens da jornada diária.
    /// </summary>
    public class Transportadora
    {
        private readonly List<Veiculo> veiculos = new List<Veiculo>();
        private readonly List<Garagem> garagens = new List<Garagem>();
        private readonly List<Viagem> viagens = new List<Viagem>();

        public bool JornadaIniciada { get; private set; }

        public IReadOnlyList<Garagem> Garagens
        {
            get { return garagens; }
        }

        // ---------- Cadastros (só com a jornada encerrada) ----------

        public Veiculo CadastrarVeiculo(int capacidade)
        {
            ExigirJornadaEncerrada("cadastrar veículo");

            int numero = veiculos.Count == 0 ? 1 : veiculos.Max(v => v.Numero) + 1;
            Veiculo veiculo = new Veiculo(numero, capacidade);
            veiculos.Add(veiculo);
            return veiculo;
        }

        public Garagem CadastrarGaragem(string nome)
        {
            ExigirJornadaEncerrada("cadastrar garagem");

            Garagem garagem = new Garagem(nome);
            if (garagens.Any(g => string.Equals(g.Nome, garagem.Nome, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Já existe uma garagem com esse nome.");

            garagens.Add(garagem);
            return garagem;
        }

        // ---------- Jornada ----------

        /// <summary>
        /// Distribui os veículos alternadamente entre as garagens (1ª van na garagem 1,
        /// 2ª van na garagem 2, ... voltando à garagem 1) e libera as viagens.
        /// </summary>
        public void IniciarJornada()
        {
            if (JornadaIniciada)
                throw new InvalidOperationException("A jornada diária já está iniciada.");
            if (garagens.Count == 0)
                throw new InvalidOperationException("Cadastre ao menos uma garagem antes de iniciar a jornada.");

            foreach (Garagem garagem in garagens)
                garagem.Esvaziar();

            for (int i = 0; i < veiculos.Count; i++)
                garagens[i % garagens.Count].Estacionar(veiculos[i]);

            JornadaIniciada = true;
        }

        /// <summary>
        /// Gera o resumo de passageiros por veículo e limpa as viagens da jornada.
        /// </summary>
        public List<ResumoVeiculo> EncerrarJornada()
        {
            if (!JornadaIniciada)
                throw new InvalidOperationException("A jornada diária não está iniciada.");

            List<ResumoVeiculo> resumo = new List<ResumoVeiculo>();
            foreach (Veiculo veiculo in veiculos)
            {
                List<Viagem> doVeiculo = viagens.Where(v => v.Veiculo == veiculo).ToList();
                resumo.Add(new ResumoVeiculo(veiculo, doVeiculo.Count, doVeiculo.Sum(v => v.Passageiros)));
            }

            viagens.Clear();
            JornadaIniciada = false;
            return resumo;
        }

        // ---------- Viagens ----------

        /// <summary>
        /// O veículo do topo da pilha de origem sai lotado, viaja e estaciona na garagem de destino.
        /// </summary>
        public Viagem LiberarViagem(Garagem origem, Garagem destino)
        {
            if (!JornadaIniciada)
                throw new InvalidOperationException("A jornada diária não foi iniciada.");
            if (origem == destino)
                throw new ArgumentException("Origem e destino devem ser garagens diferentes.");
            if (origem.EstaVazia)
                throw new InvalidOperationException(
                    "A garagem " + origem.Nome + " está vazia. Uma nova viagem só pode sair dela quando um veículo retornar.");

            Veiculo veiculo = origem.Liberar();
            destino.Estacionar(veiculo);

            Viagem viagem = new Viagem(veiculo, origem, destino, veiculo.Capacidade);
            viagens.Add(viagem);
            return viagem;
        }

        public int QuantidadeDeViagens(Garagem origem, Garagem destino)
        {
            return ViagensEntre(origem, destino).Count();
        }

        public List<Viagem> ListarViagens(Garagem origem, Garagem destino)
        {
            return ViagensEntre(origem, destino).ToList();
        }

        public int PassageirosTransportados(Garagem origem, Garagem destino)
        {
            return ViagensEntre(origem, destino).Sum(v => v.Passageiros);
        }

        // ---------- Auxiliares ----------

        private IEnumerable<Viagem> ViagensEntre(Garagem origem, Garagem destino)
        {
            return viagens.Where(v => v.Origem == origem && v.Destino == destino);
        }

        private void ExigirJornadaEncerrada(string acao)
        {
            if (JornadaIniciada)
                throw new InvalidOperationException(
                    "Não é possível " + acao + " com a jornada diária iniciada. Encerre a jornada primeiro.");
        }
    }
}
