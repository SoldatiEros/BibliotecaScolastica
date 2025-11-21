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
        private string Autore {  get; set; }
        private string Titolo {  get; set; }
        private int AnnoPubblicazione {  get; set; }
        private string Editore {  get; set; }
        private int NumeroPagine {  get; set; }

        public Libro(string autore, string titolo, int annoPubblicazione, string editore, int numeroPagine)
        {
            Autore = autore;
            Titolo = titolo;
            AnnoPubblicazione = annoPubblicazione;
            Editore = editore;
            NumeroPagine = numeroPagine;
        }

        public override string ToString()
        {
            return $"Autore: {Autore}, Titolo: {Titolo}, Anno di pubblicazione: {AnnoPubblicazione}, Editore: {Editore}, Numero pagine: {NumeroPagine}";
        }   
 
        public int readingTime()
        {
            if (NumeroPagine < 100) return 1;
            else if (NumeroPagine >= 100 && NumeroPagine <= 200) return 2;
            else return 3;
        }
    }
}
