using System;

namespace SagraEventi
{
    internal class DisplayClienti
    {

        public void MostraAvvisoPronto(object sender, RepartoProntoEventArgs e)
        {
            Console.WriteLine($">>> [DISPLAY] Ordine #{e.NumeroOrdine} ({e.NomeCliente}): la parte di {e.RepartoCompletato} è pronta al ritiro!");
        }
    }
}
