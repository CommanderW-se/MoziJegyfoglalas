using System;
using System.Text;

namespace MoziJegyfoglalas
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1:
                        {
                            HelyekKiirasa();
                            Console.ReadLine();
                            break;
                        }
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
        }

        private static int HelyesSzam()
        {
            bool r = true;
            int szam = 0;
            while (r)
            {
                Console.Clear();
                HelyekKiirasa();
                szam = SzamBekeres("Melyik széket szeretnéd lefoglalni: ");
                if (szam > 0 && szam < 21) r = false;
                else Console.WriteLine("A megadott szék nem létezik.");
            }
            return szam;
        }
        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            for (int i = 0; i < Foglalt.Length; i++)
            {
                string f = "O";
                if (Foglalt[i]) f = "X";
                Console.WriteLine($"{i+1, -10} {f, 4} {HelyAra(i+1), 10}");
            }
            Console.WriteLine();
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            int szam = HelyesSzam();
            bool r = true;
            if (!Foglalt[szam-1])
            {
                Foglalt[szam - 1] = true;
                Console.WriteLine($"A lefoglalt hely {szam} ára {HelyAra(szam)}");
            }
            else Console.WriteLine($"A {szam} számú hely le van foglalva.");
            Console.ReadLine();
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            int szam = HelyesSzam();
            if (Foglalt[szam - 1])
            {
                Foglalt[szam - 1] = false;
                Console.WriteLine($"A {szam} számú hely foglalása sikeresen visszamondva.");
            }
            else Console.WriteLine($"A {szam} számú hely nincs volt lefoglalvan.");
            Console.ReadLine();
        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            double fogdb = 0;
            int szabdb = 0;
            int bevetel = 0;
            for (int i = 0;i < Foglalt.Length;i++)
            {
                if (Foglalt[i])
                {
                    fogdb++;
                    bevetel += HelyAra(i + 1);
                }
                else szabdb++;
            }
            double szazalek = fogdb / 20 * 100;
            Console.WriteLine($"Foglalt helyke {fogdb} db, Szabad helyek {szabdb} db, Bevétel {bevetel} Ft, Kihasználtság {szazalek}%");
            Console.ReadLine();
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            for(int i = 0; i < Foglalt.Length; i++)
            {
                if (!Foglalt[i])
                {
                    Console.WriteLine($"Aze leső azabad hely: {i+1}");
                    Console.ReadLine();
                    return;
                }
            }
            Console.WriteLine("Nincs szabad hely.");
            Console.ReadLine();
        }
    }
}
