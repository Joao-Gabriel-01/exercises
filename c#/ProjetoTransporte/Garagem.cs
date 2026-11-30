using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoTransporte
{
    /// <summary>
    /// Garagem de um aeroporto. Tem um único acesso, então é uma pilha de veículos:
    /// o último a estacionar (de ré) é o primeiro a sair.
    /// </summary>
    public class Garagem
    {
        private readonly Pilha<Veiculo> veiculos = new Pilha<Veiculo>();

        public string Nome { get; }

        public int Quantidade
        {
            get { return veiculos.Quantidade; }
        }

        public bool EstaVazia
        {
            get { return veiculos.EstaVazia; }
        }

        /// <summary>Soma das capacidades dos veículos que estão na garagem.</summary>
        public int PotencialTransporte
        {
            get { return veiculos.Sum(v => v.Capacidade); }
        }

        /// <summary>Veículos na ordem de saída: o primeiro da lista é o próximo a sair.</summary>
        public List<Veiculo> Veiculos
        {
            get { return veiculos.ToList(); }
        }

        public Garagem(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome da garagem é obrigatório.");

            Nome = nome.Trim();
        }

        public void Estacionar(Veiculo veiculo)
        {
            veiculos.Empilhar(veiculo);
        }

        public Veiculo Liberar()
        {
            return veiculos.Desempilhar();
        }

        public void Esvaziar()
        {
            veiculos.Esvaziar();
        }

        public override string ToString()
        {
            return Nome;
        }
    }
}
