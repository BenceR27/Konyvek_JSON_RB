using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konyvek_JSON_RB
{
    public class Kiado
    {

        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }
        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }
    }
    public class Konyv
    {

        public string cim { get; set; }
        public string szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public string katergoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }
        public Konyv(string cim, string szerzok, Kiado kiado, int oldalszam, string katergoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.katergoriak = katergoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }

    }
}
