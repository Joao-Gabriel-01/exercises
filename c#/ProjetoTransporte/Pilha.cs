using System;
using System.Collections;
using System.Collections.Generic;

namespace ProjetoTransporte
{
    /// <summary>
    /// Pilha genérica (LIFO) implementada com nós encadeados.
    /// Só o topo é acessível: o último a entrar é o primeiro a sair.
    /// A enumeração percorre do topo até a base.
    /// </summary>
    public class Pilha<T> : IEnumerable<T>
    {
        private class No
        {
            public T Valor { get; }
            public No Abaixo { get; }

            public No(T valor, No abaixo)
            {
                Valor = valor;
                Abaixo = abaixo;
            }
        }

        private No topo;

        public int Quantidade { get; private set; }

        public bool EstaVazia
        {
            get { return topo == null; }
        }

        public void Empilhar(T item)
        {
            topo = new No(item, topo);
            Quantidade++;
        }

        public T Desempilhar()
        {
            if (topo == null)
                throw new InvalidOperationException("A pilha está vazia.");

            T valor = topo.Valor;
            topo = topo.Abaixo;
            Quantidade--;
            return valor;
        }

        public T ConsultarTopo()
        {
            if (topo == null)
                throw new InvalidOperationException("A pilha está vazia.");

            return topo.Valor;
        }

        public void Esvaziar()
        {
            topo = null;
            Quantidade = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (No atual = topo; atual != null; atual = atual.Abaixo)
                yield return atual.Valor;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
