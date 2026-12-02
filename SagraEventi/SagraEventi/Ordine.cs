using System;
using System.Collections.Generic;
using System.Text;

namespace SagraEventi
{
    internal class Ordine
    {
        private int _numeroOrdine;
        private string _nomeCliente;

        private Prodotto[] _prodotti;

        public int NumeroOrdine
        {
            get { return _numeroOrdine; }
            protected set
            {
                if (NumeroOrdine < 0)
                {
                    throw new ArgumentException("Numero ordine non minore di 0");
                }
                _numeroOrdine = value;
            }
        }

        public string NomeCliente
        {
            get { return _nomeCliente; }
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nome cliente non vuoto");
                }
                _nomeCliente = value;
            }
        }


        public Prodotto[] Prodotti
        {
            get { return _prodotti; }
            protected set
            {
                if (value.Length < 0)
                {
                    throw new ArgumentException("L'array non può essere vuoto");
                }
                _prodotti = value;
            }
        }

        public Ordine()
        {
            NomeCliente = "Sconosciuto";
            NumeroOrdine = 104;
            Prodotti = [new Prodotto("matrio", Reparto.Friggitoria)];
        }

        public Ordine(int numeroordine, string nomecliente, Prodotto[] prodottos)
        {
            NumeroOrdine = numeroordine;
            NomeCliente = nomecliente;
            Prodotti = prodottos;
        }


    }
}
