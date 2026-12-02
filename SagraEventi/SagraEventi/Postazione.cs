using System;
using System.Collections.Generic;

namespace SagraEventi
{
    internal class Postazione
    {
        public string NomePostazione { get; set; }
        public Reparto RepartoCompetenza { get; set; }

        
        public event EventHandler<RepartoProntoEventArgs> PreparazioneCompletata;

        public Postazione(string nomePostazione, Reparto repartoCompetenza)
        {
            NomePostazione = nomePostazione;
            RepartoCompetenza = repartoCompetenza;
        }

        public void GestisciNuovoOrdine(object sender, OrdineRicevutoEventArgs e)
        {
            Ordine ordineArrivato = e.OrdineRegistrato;

            List<Prodotto> mieiProdotti = new List<Prodotto>();
            foreach (Prodotto p in ordineArrivato.Prodotti)
            {
                if (p.Reparto == RepartoCompetenza)
                {
                    mieiProdotti.Add(p);
                }
            }
            if (mieiProdotti.Count > 0)
            {
                Console.Write($"   [{NomePostazione} - {RepartoCompetenza}] Sto preparando: ");
                foreach (Prodotto p in mieiProdotti)
                {
                    Console.Write($"{p.Nome} "); 
                }
                Console.WriteLine();

               
                RepartoProntoEventArgs bigliettino = new RepartoProntoEventArgs(
                    ordineArrivato.NumeroOrdine,
                    ordineArrivato.NomeCliente,
                    RepartoCompetenza
                );

                PreparazioneCompletata?.Invoke(this, bigliettino);
            }
        }
    }
}
