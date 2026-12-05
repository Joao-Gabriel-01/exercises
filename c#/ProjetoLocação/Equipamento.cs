namespace Locacao
{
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
