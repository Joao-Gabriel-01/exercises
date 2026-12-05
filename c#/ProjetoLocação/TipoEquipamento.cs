using System.Collections.Generic;

namespace Locacao
{
    public class TipoEquipamento
    {
        public int Codigo { get; private set; }
        public string Descricao { get; private set; }
        public decimal ValorDiaria { get; private set; }

        private List<Equipamento> itens = new List<Equipamento>();
        private Queue<Equipamento> disponiveis = new Queue<Equipamento>();

        public List<Equipamento> Itens
        {
            get { return itens; }
        }

        public Queue<Equipamento> Disponiveis
        {
            get { return disponiveis; }
        }

        public int QuantidadeDisponivel
        {
            get { return disponiveis.Count; }
        }

        public TipoEquipamento(int codigo, string descricao, decimal valorDiaria)
        {
            Codigo = codigo;
            Descricao = descricao;
            ValorDiaria = valorDiaria;
        }

        public Equipamento CadastrarItem(int patrimonio, bool avariado)
        {
            Equipamento e = new Equipamento(patrimonio, avariado, this);
            itens.Add(e);
            if (!avariado)
            {
                disponiveis.Enqueue(e);
            }
            return e;
        }

        public Equipamento Retirar()
        {
            return disponiveis.Dequeue();
        }

        public void Devolver(Equipamento e, bool avariado)
        {
            if (avariado)
            {
                e.Avariado = true;
            }
            else
            {
                disponiveis.Enqueue(e);
            }
        }

        public string Situacao(Equipamento e)
        {
            if (e.Avariado)
            {
                return "Avariado";
            }
            if (disponiveis.Contains(e))
            {
                return "Disponível";
            }
            return "Locado";
        }
    }
}
