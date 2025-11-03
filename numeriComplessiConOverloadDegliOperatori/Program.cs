using Library;

namespace numeriComplessiConOverloadDegliOperatori
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NumeroComplesso c = new NumeroComplesso(2, 3);
            Console.WriteLine($"Numero complesso: {c.ToString()}");
            NumeroComplesso cParsed = NumeroComplesso.Parse("4+5i");
            Console.WriteLine($"Numero complesso parsato: {cParsed}");
            if (c.TryParse("6 - 7i", out NumeroComplesso cTryParsed))
            {
                Console.WriteLine($"Numero complesso try parsato: {cTryParsed}");
            }
            else
            {
                Console.WriteLine("Parsing fallito.");
            }
            NumeroComplesso c1 = new NumeroComplesso(3, 2);
            NumeroComplesso c2 = new NumeroComplesso(1, 7);
            NumeroComplesso somma = c1 + c2;
            Console.WriteLine($"La somma di {c1} e {c2} è {somma}");
            NumeroComplesso differenza = c1 - c2;
            Console.WriteLine($"La differenza di {c1} e {c2} è {differenza}");
            NumeroComplesso prodotto = c1 * c2;
            Console.WriteLine($"Il prodotto di {c1} e {c2} è {prodotto}");
            NumeroComplesso quoziente = c1 / c2;
            Console.WriteLine($"Il quoziente di {c1} e {c2} è {quoziente}");
            if (c1 == c2)
            {
                Console.WriteLine($"{c1} è uguale a {c2}");
            }
            else if (c1 != c2)
            {
                Console.WriteLine($"{c1} non è uguale a {c2}");
            }
        }
    }
}
