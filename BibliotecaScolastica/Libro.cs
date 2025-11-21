using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaScolastica
{
    internal class Libro
    {
        //Creazione degli attributi e metodi get e set
        private string Autore {  get; set; }
        private string Titolo {  get; set; }
        private int AnnoPubblicazione {  get; set; }
        private string Editore {  get; set; }
        private int NumeroPagine {  get; set; }

        //Costruttore
        public Libro(string autore, string titolo, int annoPubblicazione, string editore, int numeroPagine)
        {
            Autore = autore;
            Titolo = titolo;
            AnnoPubblicazione = annoPubblicazione;
            Editore = editore;
            NumeroPagine = numeroPagine;
        }

        //Modifica del metodo ToString()
        public override string ToString()
        {
            return $"Autore: {Autore}, Titolo: {Titolo}, Anno di pubblicazione: {AnnoPubblicazione}, Editore: {Editore}, Numero pagine: {NumeroPagine}";
        }   
        
        //Creazione del metodo readingTime che restituisce un numero delle ore (int)
        public int readingTime()
        {
            if (NumeroPagine < 100) return 1;
            else if (NumeroPagine >= 100 && NumeroPagine <= 200) return 2;
            else return 3;
        }
    }
}
