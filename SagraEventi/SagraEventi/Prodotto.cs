using System;
using System.Collections.Generic;
using System.Text;

namespace SagraEventi
{
    public enum Reparto
    {
        Cucina,
        Friggitoria,
        Bar
    }
    internal class Prodotto
    {

        private string _nome;
        private Reparto _reparto;

        public string Nome
        {
            get { return _nome; }
            protected set
            {
               if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Errore: il nome non puo essere vuoto mannaggia a kamnal");
                }
                _nome = value;
            }
        }

        public Reparto Reparto
        {
            get { return _reparto; }
            protected set
            {
                _reparto = value;
            }
        }

        public Prodotto()
        {
            Nome = "";
            Reparto = Reparto.Friggitoria;
        }

        public Prodotto(string nome, Reparto reparto)
        {
            Nome = nome;
            Reparto = reparto;
        }


    }
}
