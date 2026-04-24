using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BeleptetoRendszer
{
    class Esemeny
    {
        public string Kod { get; set; }
        public string Ido { get; set; }
        public int Tipus { get; set; }
        public int Percben => int.Parse(Ido.Split(':')[0]) * 60 + int.Parse(Ido.Split(':')[1]);

        public Esemeny(string sor)
        {
            string[] s = sor.Split(' ');
            Kod = s[0];
            Ido = s[1];
            Tipus = int.Parse(s[2]);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. feladat
            List<Esemeny> esemenyek = new List<Esemeny>();
            foreach (var sor in File.ReadAllLines("bedat.txt"))
            {
                if (!string.IsNullOrWhiteSpace(sor))
                    esemenyek.Add(new Esemeny(sor));
            }

            // 2. feladat
            Console.WriteLine("2. feladat");
            var elso = esemenyek.First(e => e.Tipus == 1);
            var utolso = esemenyek.Last(e => e.Tipus == 2);
            Console.WriteLine($"Az első tanuló {elso.Ido}-kor lépett be a főkapun.");
            Console.WriteLine($"Az utolsó tanuló {utolso.Ido}-kor lépett ki a főkapun.");

            // 3. feladat
            using (StreamWriter sw = new StreamWriter("kesok.txt"))
            {
                var kesok = esemenyek.Where(e => e.Tipus == 1 && e.Percben > (7 * 60 + 50) && e.Percben <= (8 * 60 + 15));
                foreach (var k in kesok)
                {
                    sw.WriteLine($"{k.Ido} {k.Kod}");
                }
            }

            // 4. feladat
            Console.WriteLine("4. feladat");
            int ebedelokSzama = esemenyek.Count(e => e.Tipus == 3);
            Console.WriteLine($"A menzán aznap {ebedelokSzama} tanuló ebédelt.");

            // 5. feladat
            Console.WriteLine("5. feladat");
            int konyvtarasok = esemenyek.Where(e => e.Tipus == 4).Select(e => e.Kod).Distinct().Count();
            Console.WriteLine($"Aznap {konyvtarasok} tanuló kölcsönzött a könyvtárban.");
            if (konyvtarasok > ebedelokSzama)
                Console.WriteLine("Többen voltak, mint a menzán.");
            else
                Console.WriteLine("Nem voltak többen, mint a menzán.");

            // 6. feladat
            Console.WriteLine("6. feladat");
            Console.WriteLine("Az érintett tanulók:");
            var erintettek = esemenyek.Where(e => e.Tipus == 1 && e.Percben > (10 * 60 + 50) && e.Percben < (11 * 60)).Select(e => e.Kod).Distinct();

            Console.WriteLine(string.Join(" ", erintettek));

            // 7. feladat
            Console.WriteLine("7. feladat");
            Console.Write("Egy tanuló azonosítója=");
            string keresettKod = Console.ReadLine();

            var tanuloEsemenyei = esemenyek.Where(e => e.Kod == keresettKod).ToList();

            if (tanuloEsemenyei.Count == 0)
            {
                Console.WriteLine("Ilyen azonosítójú tanuló aznap nem volt az iskolában.");
            }
            else
            {
                var elsoBe = tanuloEsemenyei.First(e => e.Tipus == 1).Percben;
                var utolsoKi = tanuloEsemenyei.Last(e => e.Tipus == 2).Percben;
                int kulonbseg = utolsoKi - elsoBe;

                int ora = kulonbseg / 60;
                int perc = kulonbseg % 60;
                Console.WriteLine($"A tanuló érkezése és távozása között {ora} óra {perc} perc telt el.");
            }
        }
    }
}