using System;
using System.Collections.Generic;
using System.Text;

namespace tpmodul12_103082430003
{
    public class CariTanda
    {
        public string CariTandaBilangan(int angka)
        {
            if (angka < 0) return "negatif";
            else if (angka > 0) return "positif";
            else return "Nol";
        }
    }
}
