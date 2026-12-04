using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace MoziHelyfoglalás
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
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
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
                int helyszam = i + 1;
                string allapot = Foglalt[i] ? "X" : "O";
                int ar = HelyAra(helyszam);
                Console.WriteLine($"Hely {helyszam}: Állapot: {allapot}, Ár: {ar} Ft ");
            }
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            int helyszam = SzamBekeres("Kérem a helyszámot (1-20): ");
            if (helyszam < 1 || helyszam > 20)
            {  
                Console.WriteLine("Hiba! 1 és 20 közötti számot kell megadni.");
                return;
            }
            if (Foglalt[helyszam - 1]==true)
            {   
                Console.WriteLine("Hiba! A hely már foglalt.");
                return;
            }
            else
            {
                Foglalt[helyszam - 1] = true;
                Console.WriteLine($"{helyszam}. hely sikeresen lefoglalva. A hely ára: {HelyAra(helyszam)} Ft");
            }
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            int helyszam = SzamBekeres("Kérem a helyszámot (1-20): ");
            if (helyszam < 1 || helyszam > 20)
            {
                Console.WriteLine("Hiba! 1 és 20 közötti számot kell megadni.");
                return;
            }
            if (Foglalt[helyszam - 1] == false)
            {
                Console.WriteLine("Hiba! A hely még nem volt le foglalva.");
                return;
            }
            else
            {
                Foglalt[helyszam - 1] = false;
                Console.WriteLine($"{helyszam}. hely sikeresen lemondva.");
            }
        }


        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            int foglaltHelyek = 0;
            int osszeg = 0;
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i]==true)
                {
                    foglaltHelyek++;
                    osszeg += HelyAra(i+1);
                }
            }
            Console.WriteLine($"Foglalt helyek: {foglaltHelyek} db");
            Console.WriteLine($"Szabad helyek: {20 - foglaltHelyek} db");
            Console.WriteLine($"Bevétel: {osszeg} Ft");
            Console.WriteLine($"Kihasználtság: {(double)foglaltHelyek / 20 * 100:F2}%");
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            bool vanHely = false;
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i] == false)
                {
                    Console.WriteLine($"Az első szabad hely: {i + 1}");
                    vanHely = true;
                    return;
                }
            }
            if (vanHely == false)
            {
                Console.WriteLine("Nincs szabad hely.");
            }
        }
    }
}
