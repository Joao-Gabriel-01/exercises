// Projeto 12 - Locação (Final)
// Aluno: João Gabriel da Silva

namespace Locacao
{
    // Linha do contrato: um TIPO de equipamento e a quantidade pedida.
    public class ItemContrato
    {
        public TipoEquipamento Tipo { get; private set; }
        public int Quantidade { get; set; }

        public ItemContrato(TipoEquipamento tipo, int quantidade)
        {
            Tipo = tipo;
            Quantidade = quantidade;
        }

        // Valor de uma diária desta linha (quantidade x valor da diária do tipo).
        public decimal ValorDiario
        {
            get { return Quantidade * Tipo.ValorDiaria; }
        }
    }
}
