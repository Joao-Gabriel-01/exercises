using System;

namespace ProjetoTransporte
{
    /// <summary>
    /// Van da frota. A capacidade é a lotação completa: o veículo só sai com ela cheia.
    /// </summary>
    public class Veiculo
    {
        public int Numero { get; }
        public int Capacidade { get; }

        public Veiculo(int numero, int capacidade)
        {
            if (numero <= 0)
                throw new ArgumentException("O número do veículo deve ser maior que zero.");
            if (capacidade <= 0)
                throw new ArgumentException("A capacidade deve ser maior que zero.");

            Numero = numero;
            Capacidade = capacidade;
        }

        public override string ToString()
        {
            return $"Van {Numero} (capacidade: {Capacidade})";
        }
    }
}
