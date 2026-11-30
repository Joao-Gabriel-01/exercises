using System;

namespace ProjetoTransporte
{
    /// <summary>
    /// Ocorrência de uma viagem de uma garagem (origem) para outra (destino).
    /// </summary>
    public class Viagem
    {
        public Veiculo Veiculo { get; }
        public Garagem Origem { get; }
        public Garagem Destino { get; }
        public int Passageiros { get; }
        public DateTime DataHora { get; }

        public Viagem(Veiculo veiculo, Garagem origem, Garagem destino, int passageiros)
        {
            Veiculo = veiculo;
            Origem = origem;
            Destino = destino;
            Passageiros = passageiros;
            DataHora = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{DataHora:HH:mm:ss} | Van {Veiculo.Numero} | {Origem.Nome} -> {Destino.Nome} | {Passageiros} passageiro(s)";
        }
    }
}
