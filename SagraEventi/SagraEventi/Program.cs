using System;

namespace SagraEventi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cassa cassa = new Cassa();

            Postazione griglia = new Postazione("Griglia", Reparto.Cucina);
            Postazione friggitrice = new Postazione("Friggitrice", Reparto.Friggitoria);
            Postazione spina = new Postazione("Spina", Reparto.Bar);

            DisplayClienti display = new DisplayClienti();

            cassa.NuovoOrdine += griglia.GestisciNuovoOrdine;
            cassa.NuovoOrdine += friggitrice.GestisciNuovoOrdine;
            cassa.NuovoOrdine += spina.GestisciNuovoOrdine;

            griglia.PreparazioneCompletata += display.MostraAvvisoPronto;
            friggitrice.PreparazioneCompletata += display.MostraAvvisoPronto;
            spina.PreparazioneCompletata += display.MostraAvvisoPronto;

            Prodotto[] prodotti1 = { new Prodotto("Birra Media", Reparto.Bar), new Prodotto("Acqua", Reparto.Bar) };
            Ordine ordine1 = new Ordine(101, "Mario", prodotti1);
            cassa.RegistraOrdine(ordine1);
            Prodotto[] prodotti2 = {
                new Prodotto("Costicine", Reparto.Cucina),
                new Prodotto("Patatine Fritte", Reparto.Friggitoria),
                new Prodotto("Vino Rosso", Reparto.Bar)
            };
            Ordine ordine2 = new Ordine(102, "Luca", prodotti2);
            cassa.RegistraOrdine(ordine2);

            Prodotto[] prodotti3 = {
                new Prodotto("Salsiccia", Reparto.Cucina),
                new Prodotto("Olive Ascolane", Reparto.Friggitoria)
            };
            Ordine ordine3 = new Ordine(103, "Giulia", prodotti3);
            cassa.RegistraOrdine(ordine3);

            Console.ReadLine();
        }
    }
}
