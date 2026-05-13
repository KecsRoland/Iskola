using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iskola
{
    public  class Iskola
    {
        public int ev { get; private set; }
        public char osztaly { get; private set; }
        public string nev { get; private set; }

        public Iskola(int ev, char osztaly, string nev)
        {
            this.ev = ev;
            this.osztaly = osztaly;
            this.nev = nev;
        }
        // Függvény a sor feldolgozására
        public Iskola(string sor)
        {
            var adatok = sor.Split(';');

            if (adatok.Length != 3)
            {
                throw new ArgumentException("Hibás adat sor!");
            }

            this.ev = int.Parse(adatok[0]);
            this.osztaly = char.Parse(adatok[1]);
            this.nev = adatok[2];
        }
        //Függvény az azonosító létrehozására
        public string Azonosito()
        {
            string vezeteknev = nev.Split(' ')[0];
            string keresztnev = nev.Split(' ')[1];

            string azonosito = $"{ev.ToString().Last()}{osztaly}{vezeteknev.Substring(0,3)}{keresztnev.Substring(0,3)}";
            return azonosito;
        }
        public override string ToString()
        {
            return $"{ev};{osztaly};{nev}";
        }
    }
}
