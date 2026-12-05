namespace Locacao
{
    public class ItemContrato
    {
        public TipoEquipamento Tipo { get; private set; }
        public int Quantidade { get; set; }

        public ItemContrato(TipoEquipamento tipo, int quantidade)
        {
            Tipo = tipo;
            Quantidade = quantidade;
        }

        public decimal ValorDiario
        {
            get { return Quantidade * Tipo.ValorDiaria; }
        }
    }
}
