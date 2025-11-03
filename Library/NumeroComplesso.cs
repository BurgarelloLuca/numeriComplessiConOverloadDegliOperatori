using System;

namespace Library
{
    public class NumeroComplesso
    {
        public int ParteReale { get; set; }
        public int ParteImmaginaria { get; set; }

        public NumeroComplesso(int parteReale, int parteImmaginaria)
        {
            ParteReale = parteReale;
            ParteImmaginaria = parteImmaginaria;
        }
        public override string ToString()
        {
            if (ParteImmaginaria == 0)              //es. 3, 5+0i
                return ParteReale.ToString();
            if (ParteReale == 0)                    //es. 2i, 0-4i
            {
                if (ParteImmaginaria == 1)
                    return "i";
                if (ParteImmaginaria == -1)
                    return "-i";
                return $"{ParteImmaginaria}i";
            }
            string segno = ParteImmaginaria >= 0 ? "+" : "-";        //es. 3+2i, 4-5i
            int numeroSenzaSegno = Math.Abs(ParteImmaginaria);
            string stringaParteImmaginaria = numeroSenzaSegno == 1 ? "i" : $"{numeroSenzaSegno}i";
            return $"{ParteReale}{segno}{stringaParteImmaginaria}";
        }

        public static NumeroComplesso Parse(string s)
        {
            if (s is null)
                throw new Exception("la stringa non può essere nulla");
            string t = s.Trim().Replace(" ", "");
            if (t.Length == 0)
                throw new Exception("La stringa non può essere vuota");

            bool isImmaginario = t.EndsWith("i", StringComparison.OrdinalIgnoreCase);
            int reale = 0;
            int immaginaria = 0;

            if (isImmaginario)
            {
                string core = t.Substring(0, t.Length - 1);         // toglie la "i" finale

                if (string.IsNullOrEmpty(core))
                {
                    immaginaria = 1;                                // "i"
                    return new NumeroComplesso(0, immaginaria);
                }
                if (core == "+")
                {
                    immaginaria = 1;
                    return new NumeroComplesso(0, immaginaria);
                }
                if (core == "-")                                    // "-i"
                {
                    immaginaria = -1;
                    return new NumeroComplesso(0, immaginaria);
                }
                int dividiRealeImmaginaria = -1;
                for (int i = core.Length - 1; i >= 1; i--)          //trova l'inizio della parte immaginaria
                {
                    char c = core[i];
                    if (c == '+' || c == '-')
                    {
                        dividiRealeImmaginaria = i;
                        break;
                    }
                }
                string realeStringa = null;
                string immaginariaString = null;

                if (dividiRealeImmaginaria > 0)
                {
                    realeStringa = core.Substring(0, dividiRealeImmaginaria);
                    immaginariaString = core.Substring(dividiRealeImmaginaria);
                }
                else
                {
                    immaginariaString = core;               // solo parte immaginaria
                }
                if (string.IsNullOrEmpty(immaginariaString))
                    throw new Exception("parte immaginaria non valida");
                if (immaginariaString == "+")
                    immaginaria = 1;
                else if (immaginariaString == "-")
                    immaginaria = -1;
                else
                {
                    if (!int.TryParse(immaginariaString, out immaginaria))
                        throw new Exception($"Parte immaginaria non valida: '{immaginariaString}'.");
                }
                if (!string.IsNullOrEmpty(realeStringa))
                {
                    if (!int.TryParse(realeStringa, out reale))
                        throw new Exception($"Parte reale non valida: '{realeStringa}'.");
                }
                return new NumeroComplesso(reale, immaginaria);
            }
            else
            {
                if (!int.TryParse(t, out reale))                                    // solo parte reale
                    throw new Exception($"Parte reale non valida: '{t}'.");
                return new NumeroComplesso(reale, 0);
            }
        }


        public bool TryParse(string s, out NumeroComplesso result)
        {
            try
            {
                result = Parse(s);
                return true;
            }
            catch
            {
                result = null;
                return false;
            }
        }
        public static NumeroComplesso operator +(NumeroComplesso a, NumeroComplesso b)
        {
            return new NumeroComplesso(a.ParteReale + b.ParteReale, a.ParteImmaginaria + b.ParteImmaginaria);
        }
        public static NumeroComplesso operator -(NumeroComplesso a, NumeroComplesso b)
        {
            return new NumeroComplesso(a.ParteReale - b.ParteReale, a.ParteImmaginaria - b.ParteImmaginaria);
        }
        public static NumeroComplesso operator *(NumeroComplesso a, NumeroComplesso b)
        {
            int parteReale = a.ParteReale * b.ParteReale - a.ParteImmaginaria * b.ParteImmaginaria;
            int parteImmaginaria = a.ParteReale * b.ParteImmaginaria + a.ParteImmaginaria * b.ParteReale;
            return new NumeroComplesso(parteReale, parteImmaginaria);
        }
        public static NumeroComplesso operator /(NumeroComplesso a, NumeroComplesso b)
        {
            int denominatore = b.ParteReale * b.ParteReale + b.ParteImmaginaria * b.ParteImmaginaria;
            int parteReale = (a.ParteReale * b.ParteReale + a.ParteImmaginaria * b.ParteImmaginaria) / denominatore;
            int parteImmaginaria = (a.ParteImmaginaria * b.ParteReale - a.ParteReale * b.ParteImmaginaria) / denominatore;
            return new NumeroComplesso(parteReale, parteImmaginaria);
        }

        public static bool operator ==(NumeroComplesso a, NumeroComplesso b)
        {
            return a.ParteReale == b.ParteReale && a.ParteImmaginaria == b.ParteImmaginaria;
        }
        public static bool operator !=(NumeroComplesso a, NumeroComplesso b)
        {
            return !(a == b);
        }
    }
}
