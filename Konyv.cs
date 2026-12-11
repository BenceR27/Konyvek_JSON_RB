using System;
using System.Collections.Generic;

namespace Konyvek_JSON_RB
{
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public override string ToString()
        {
            return nev + " (" + kiadas_ev + ", " + orszag + ")";
        }
    }

    public class Konyv
    {
        public string cim { get; set; }

        public List<string> szerzok;

        public string SzerzokSzoveg => szerzok != null ? string.Join(", ", szerzok) : "";

        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }

        public List<string> kategoriak;

        public string KategoriakSzoveg => kategoriak != null ? string.Join(", ", kategoriak) : "";

        public int ar { get; set; }
        public bool elkeszult { get; set; }
    }
}