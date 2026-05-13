namespace Iskola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Diákok listája
            List<Iskola> diakok = new List<Iskola>();

            string[] sorok = File.ReadAllLines("nevek.txt");

            // Diákok beolvasása
            for (int i = 0; i < sorok.Length; i++)
            {
                try
                {
                    Iskola diak = new Iskola(sorok[i]);
                    diakok.Add(diak);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Hiba beolvasás során {ex.Message}");
                }
            }

            int tanulok = diakok.Count;

            // Diákok kiíratása
            for (int i = 0; i < diakok.Count; i++)
            {
                Console.WriteLine(diakok[i].ToString());
            }
            Console.WriteLine($"Összes diák száma: {tanulok}");

            // Első és utolsó diák azonosítója
            Console.WriteLine($"Első diák azonosítója: {diakok[0].Azonosito()}");
            Console.WriteLine($"Utolsó diák azonosítója: {diakok[^1].Azonosito()}");

            // Összes tanuló azonosítója és neve txt fájlba
            using (StreamWriter sw = new StreamWriter("azonositok.txt"))
            {
                for (int i = 0; i < diakok.Count; i++)
                {
                    sw.WriteLine($"{diakok[i].Azonosito()} {diakok[i].nev}");
                }
            }
        }
    }
}
