using System.Collections.Generic;
using System.Text;

namespace Locacao
{
    public class Locadora
    {
        private List<TipoEquipamento> tipos = new List<TipoEquipamento>();
        private List<Contrato> contratos = new List<Contrato>();
        private int proximoContrato = 1;

        public List<TipoEquipamento> Tipos
        {
            get { return tipos; }
        }

        public int ProximoNumero
        {
            get { return proximoContrato; }
        }

        public TipoEquipamento BuscarTipo(int codigo)
        {
            foreach (TipoEquipamento t in tipos)
            {
                if (t.Codigo == codigo)
                {
                    return t;
                }
            }
            return null;
        }

        public Equipamento BuscarEquipamento(int patrimonio)
        {
            foreach (TipoEquipamento t in tipos)
            {
                foreach (Equipamento e in t.Itens)
                {
                    if (e.Patrimonio == patrimonio)
                    {
                        return e;
                    }
                }
            }
            return null;
        }

        public Contrato BuscarContrato(int numero)
        {
            foreach (Contrato c in contratos)
            {
                if (c.Numero == numero)
                {
                    return c;
                }
            }
            return null;
        }

        public bool CadastrarTipo(int codigo, string descricao, decimal valorDiaria)
        {
            if (BuscarTipo(codigo) != null)
            {
                return false;
            }
            tipos.Add(new TipoEquipamento(codigo, descricao, valorDiaria));
            return true;
        }

        public List<Contrato> ContratosPendentes()
        {
            List<Contrato> lista = new List<Contrato>();
            foreach (Contrato c in contratos)
            {
                if (!c.Liberado)
                {
                    lista.Add(c);
                }
            }
            return lista;
        }

        public List<Contrato> ContratosLiberados()
        {
            List<Contrato> lista = new List<Contrato>();
            foreach (Contrato c in contratos)
            {
                if (c.Liberado)
                {
                    lista.Add(c);
                }
            }
            return lista;
        }

        public void AdicionarContrato(Contrato c)
        {
            contratos.Add(c);
            proximoContrato++;
        }

        public bool Liberar(Contrato c, out string erro)
        {
            StringBuilder faltas = new StringBuilder();
            foreach (ItemContrato ic in c.Itens)
            {
                if (ic.Tipo.QuantidadeDisponivel < ic.Quantidade)
                {
                    faltas.AppendLine("  - " + ic.Tipo.Descricao + ": pedido " + ic.Quantidade
                        + ", disponível " + ic.Tipo.QuantidadeDisponivel);
                }
            }
            if (faltas.Length > 0)
            {
                erro = "Não há equipamentos disponíveis suficientes:\n" + faltas.ToString().TrimEnd();
                return false;
            }

            List<Equipamento> saida = new List<Equipamento>();
            foreach (ItemContrato ic in c.Itens)
            {
                for (int i = 0; i < ic.Quantidade; i++)
                {
                    saida.Add(ic.Tipo.Retirar());
                }
            }

            for (int i = saida.Count - 1; i >= 0; i--)
            {
                c.ItensLiberados.Push(saida[i]);
            }

            c.Liberado = true;
            erro = null;
            return true;
        }

        public Equipamento Devolver(Contrato c, bool avariado)
        {
            Equipamento e = c.ItensLiberados.Pop();
            e.Tipo.Devolver(e, avariado);
            return e;
        }

        public void EncerrarContrato(Contrato c)
        {
            contratos.Remove(c);
        }
    }
}
