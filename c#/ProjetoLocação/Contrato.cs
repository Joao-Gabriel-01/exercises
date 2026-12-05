using System;
using System.Collections.Generic;

namespace Locacao
{
    public class Contrato
    {
        public int Numero { get; private set; }
        public DateTime DataSaida { get; private set; }
        public DateTime DataRetorno { get; private set; }
        public bool Liberado { get; set; }

        private List<ItemContrato> itens = new List<ItemContrato>();
        private Stack<Equipamento> itensLiberados = new Stack<Equipamento>();

        public List<ItemContrato> Itens
        {
            get { return itens; }
        }

        public Stack<Equipamento> ItensLiberados
        {
            get { return itensLiberados; }
        }

        public Contrato(int numero, DateTime dataSaida, DateTime dataRetorno)
        {
            Numero = numero;
            DataSaida = dataSaida;
            DataRetorno = dataRetorno;
            Liberado = false;
        }

        public void AdicionarItem(TipoEquipamento tipo, int quantidade)
        {
            foreach (ItemContrato ic in itens)
            {
                if (ic.Tipo.Codigo == tipo.Codigo)
                {
                    ic.Quantidade += quantidade;
                    return;
                }
            }
            itens.Add(new ItemContrato(tipo, quantidade));
        }

        
        public int Dias
        {
            get
            {
                int d = (DataRetorno.Date - DataSaida.Date).Days;
                if (d < 1)
                {
                    d = 1;
                }
                return d;
            }
        }

        public int TotalEquipamentos
        {
            get
            {
                int total = 0;
                foreach (ItemContrato ic in itens)
                {
                    total += ic.Quantidade;
                }
                return total;
            }
        }

        public decimal ValorTotal
        {
            get
            {
                decimal diario = 0;
                foreach (ItemContrato ic in itens)
                {
                    diario += ic.ValorDiario;
                }
                return diario * Dias;
            }
        }
    }
}
