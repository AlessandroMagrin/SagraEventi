using System;
using System.Collections.Generic;
using System.Text;

namespace SagraEventi
{
    internal class RepartoProntoEventArgs : EventArgs 
    {
        public int NumeroOrdine { get; }
        public string NomeCliente { get; }
        public Reparto RepartoCompletato { get; }

        public RepartoProntoEventArgs(int numeroOrdine, string nomeCliente, Reparto repartoCompletato)
        {
            NumeroOrdine = numeroOrdine;
            NomeCliente = nomeCliente;
            RepartoCompletato = repartoCompletato;
        }
    }
}
