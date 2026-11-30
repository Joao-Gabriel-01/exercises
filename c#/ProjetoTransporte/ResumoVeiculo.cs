namespace ProjetoTransporte
{
    /// <summary>
    /// Linha do relatório gerado no encerramento da jornada (um registro por veículo).
    /// </summary>
    public class ResumoVeiculo
    {
        public Veiculo Veiculo { get; }
        public int Viagens { get; }
        public int Passageiros { get; }

        public ResumoVeiculo(Veiculo veiculo, int viagens, int passageiros)
        {
            Veiculo = veiculo;
            Viagens = viagens;
            Passageiros = passageiros;
        }
    }
}
