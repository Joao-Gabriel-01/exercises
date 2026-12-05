// Projeto 12 - Locação (Final)
// Aluno: João Gabriel da Silva

using System.Collections.Generic;

namespace Locacao
{
    // Tipo de equipamento: identificação, descrição e valor da diária.
    // Guarda todos os itens cadastrados e a FILA DE DISPONIBILIDADE:
    // quem sai do estoque é sempre o primeiro da fila, e quem volta
    // entra no final dela (rodízio no uso dos itens do mesmo tipo).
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

        // Cadastra um item neste tipo. Item avariado fica no cadastro,
        // mas não entra na fila de disponibilidade (não pode ser locado).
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

        // Retira o próximo item da fila (o que está há mais tempo parado).
        public Equipamento Retirar()
        {
            return disponiveis.Dequeue();
        }

        // Devolução: sem avaria, volta para o FINAL da fila;
        // com avaria, é marcado e fica fora de circulação.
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
