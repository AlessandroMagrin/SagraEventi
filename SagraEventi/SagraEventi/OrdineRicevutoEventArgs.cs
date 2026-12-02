using System;
using System.Collections.Generic;
using System.Text;

namespace SagraEventi
{
    internal class OrdineRicevutoEventArgs : EventArgs
    {
        public Ordine OrdineRegistrato { get; }

        public OrdineRicevutoEventArgs(Ordine ordine)
        {
            OrdineRegistrato = ordine;
        }
    }
}
