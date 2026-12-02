using System;
using System.Collections.Generic;
using System.Text;

namespace SagraEventi
{
    internal class Cassa
    {
        public event EventHandler<OrdineRicevutoEventArgs> NuovoOrdine;

        public void RegistraOrdine(Ordine ordine)
        {
            Console.WriteLine($"\n[CASSA] Pagamento confermato per Ordine #{ordine.NumeroOrdine} ({ordine.NomeCliente}).");

            NuovoOrdine?.Invoke(this, new OrdineRicevutoEventArgs(ordine));
        }
    }
}
