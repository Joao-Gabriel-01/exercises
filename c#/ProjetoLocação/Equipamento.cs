// Projeto 12 - Locação (Final)
// Aluno: João Gabriel da Silva

namespace Locacao
{
    // Item físico do estoque (um computador, uma impressora, um datashow...).
    // Cada item pertence a um tipo e é identificado pelo número de patrimônio.
    public class Equipamento
    {
        public int Patrimonio { get; private set; }
        public bool Avariado { get; set; }
        public TipoEquipamento Tipo { get; private set; }

        public Equipamento(int patrimonio, bool avariado, TipoEquipamento tipo)
        {
            Patrimonio = patrimonio;
            Avariado = avariado;
            Tipo = tipo;
        }

        public override string ToString()
        {
            return "Patrimônio " + Patrimonio + " (" + Tipo.Descricao + ")";
        }
    }
}
