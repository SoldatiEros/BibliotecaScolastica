using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaScolastica
{
    internal class Biblioteca
    {
        private string Nome { get; set; }
        private string Indirizzo { get; set; }
        private TimeOnly OrarioApertura { get; set; }
        private TimeOnly OrarioChiusura { get; set; }
        private List<string> ElencoLibri { get; set; }

        public Biblioteca(string nome, string indirizzo, TimeOnly orarioApertura, TimeOnly orarioChiusura, List<string> elencoLibri)
        {
            Nome = nome;
            Indirizzo = indirizzo;
            OrarioApertura = orarioApertura;
            OrarioChiusura = orarioChiusura;
            ElencoLibri = elencoLibri;
        }
    }
}
