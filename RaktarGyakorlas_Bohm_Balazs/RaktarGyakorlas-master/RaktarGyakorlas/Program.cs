using System;
using System.Collections.Generic;
using System.Linq;
using RaktarGyakorlas.Modell;
using RaktarGyakorlas.Repository;

namespace RaktarGyakorlas
{
    internal class Program
    {
        static AruNyilvantartas Ekszerek;
        static UgyfelNyilvantartas Ugyfelek;
        static DolgozoNyilvantartas Dolgozok;
        static RendelesNyilvantartas Rendelesek;

        static void Main(string[] args)
        {
            Ekszerek = new AruNyilvantartas();
            Ugyfelek = new UgyfelNyilvantartas();
            Dolgozok = new DolgozoNyilvantartas();
            Rendelesek = new RendelesNyilvantartas();

            ConsoleKey key;

            do
            {
                Console.Clear();
                Console.WriteLine("=== RAKTÁR NYILVÁNTARTÁS ===");
                Console.WriteLine("1 - Új áru felvétele");
                Console.WriteLine("2 - Összes áru listázása");
                Console.WriteLine("3 - Áru keresése ID alapján");
                Console.WriteLine("4 - Áru keresése név alapján");
                Console.WriteLine("5 - Áru módosítása");
                Console.WriteLine("6 - Áru törlése");

                Console.WriteLine();
                Console.WriteLine("=== ÜGYFELEK ===");
                Console.WriteLine("7 - Új ügyfél felvétele");
                Console.WriteLine("8 - Összes ügyfél listázása");
                Console.WriteLine("9 - Ügyfél keresése ID alapján");
                Console.WriteLine("0 - Ügyfél keresése Email alapján");
                Console.WriteLine("A - Ügyfél módosítása");
                Console.WriteLine("B - Ügyfél törlése");

                Console.WriteLine();
                Console.WriteLine("=== DOLGOZÓK ===");
                Console.WriteLine("C - Új dolgozó felvétele");
                Console.WriteLine("D - Összes dolgozó listázása");
                Console.WriteLine("E - Dolgozó keresése ID alapján");
                Console.WriteLine("F - Dolgozó keresése Email alapján");
                Console.WriteLine("G - Dolgozó módosítása");
                Console.WriteLine("H - Dolgozó törlése");

                Console.WriteLine();
                Console.WriteLine("=== RENDELÉSEK ===");
                Console.WriteLine("I - Új rendelés");
                Console.WriteLine("J - Összes rendelés");
                Console.WriteLine("K - Rendelés keresése ID alapján");
                Console.WriteLine("L - Rendelések listázása ügyfél ID alapján");
                Console.WriteLine("M - Rendelés törlése");
                Console.WriteLine("N - Rendelés státusz módosítása");

                Console.WriteLine();
                Console.WriteLine("ESC - Kilépés");
                Console.Write("Választás: ");

                key = Console.ReadKey().Key;
                Console.WriteLine();

                bool futottValami = true;

                switch (key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        UjAru();
                        break;

                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        OsszesAru();
                        break;

                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        KeresesAruId();
                        break;

                    case ConsoleKey.D4:
                    case ConsoleKey.NumPad4:
                        KeresesAruTitle();
                        break;

                    case ConsoleKey.D5:
                    case ConsoleKey.NumPad5:
                        AruModositas();
                        break;

                    case ConsoleKey.D6:
                    case ConsoleKey.NumPad6:
                        AruTorles();
                        break;

                    case ConsoleKey.D7:
                    case ConsoleKey.NumPad7:
                        UjUgyfel();
                        break;

                    case ConsoleKey.D8:
                    case ConsoleKey.NumPad8:
                        OsszesUgyfel();
                        break;

                    case ConsoleKey.D9:
                    case ConsoleKey.NumPad9:
                        UgyfelKeresesId();
                        break;

                    case ConsoleKey.D0:
                    case ConsoleKey.NumPad0:
                        UgyfelKeresesEmail();
                        break;

                    case ConsoleKey.A:
                        UgyfelModositas();
                        break;

                    case ConsoleKey.B:
                        UgyfelTorles();
                        break;

                    case ConsoleKey.C:
                        UjDolgozo();
                        break;

                    case ConsoleKey.D:
                        OsszesDolgozo();
                        break;

                    case ConsoleKey.E:
                        DolgozoKeresesId();
                        break;

                    case ConsoleKey.F:
                        DolgozoKeresesEmail();
                        break;

                    case ConsoleKey.G:
                        DolgozoModositas();
                        break;

                    case ConsoleKey.H:
                        DolgozoTorles();
                        break;

                    case ConsoleKey.I:
                        UjRendeles();
                        break;

                    case ConsoleKey.J:
                        OsszesRendeles();
                        break;

                    case ConsoleKey.K:
                        RendelesKeresesId();
                        break;

                    case ConsoleKey.L:
                        RendelesekUgyfelhez();
                        break;

                    case ConsoleKey.M:
                        RendelesTorles();
                        break;

                    case ConsoleKey.N:
                        RendelesStatusz();
                        break;


                    case ConsoleKey.Escape:
                        futottValami = false;
                        break;


                    default:
                        futottValami = false;
                        Console.WriteLine($"Ismeretlen választás: {key}");
                        break;
                }

                if (key != ConsoleKey.Escape)
                {
                    Console.WriteLine();
                    Console.WriteLine("Tovább: bármely billentyű...");
                    Console.ReadKey();
                }

            } while (key != ConsoleKey.Escape);
        }


        static void UjAru()
        {
            Console.Write("Megnevezés: ");
            string title = Console.ReadLine();

            Console.Write("Leírás: ");
            string description = Console.ReadLine();

            Console.Write("Ár: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Ekszerek.UjAruFelvesz(title, description, price);
            Console.WriteLine("✔ Áru felvéve");
        }

        static void OsszesAru()
        {
            var lista = Ekszerek.OsszesAruLekerdez();

            if (!lista.Any())
            {
                Console.WriteLine("Nincs rögzített áru.");
                return;
            }

            foreach (var aru in lista)
                Console.WriteLine(aru);
        }

        static void KeresesAruId()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            var aru = Ekszerek.AruLekerdezIdAlapjan(id);

            if (aru == null)
            {
                Console.WriteLine("Nincs ilyen áru.");
                return;
            }

            Console.WriteLine(aru);
        }

        static void KeresesAruTitle()
        {
            Console.Write("Név részlet: ");
            string title = Console.ReadLine();

            var aru = Ekszerek.AruLekerdezTitleAlapjan(title);

            if (aru == null)
            {
                Console.WriteLine("Nincs találat.");
                return;
            }

            Console.WriteLine(aru);
        }

        static void AruModositas()
        {
            Console.Write("Módosítandó ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Új megnevezés: ");
            string title = Console.ReadLine();

            Console.Write("Új leírás: ");
            string description = Console.ReadLine();

            Console.Write("Új ár: ");
            decimal price = decimal.Parse(Console.ReadLine());

            bool siker = Ekszerek.AruModositasaIdAlapjan(id, title, description, price);
            Console.WriteLine(siker ? "✔ Sikeres módosítás" : "✖ Nincs ilyen áru");
        }

        static void AruTorles()
        {
            Console.Write("Törlendő ID: ");
            int id = int.Parse(Console.ReadLine());

            bool siker = Ekszerek.AruTorleseIdAlapjan(id);
            Console.WriteLine(siker ? "✔ Áru törölve" : "✘ Nincs ilyen áru");
        }



        static void UjUgyfel()
        {
            Console.Write("Név: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Telefon: ");
            string phone = Console.ReadLine();

            Console.Write("Cím: ");
            string address = Console.ReadLine();

            Ugyfelek.UjUgyfelFelvesz(name, email, phone, address);
            Console.WriteLine("✔ Ügyfél felvéve");
        }

        static void OsszesUgyfel()
        {
            var lista = Ugyfelek.OsszesUgyfelLekerdez();

            if (!lista.Any())
            {
                Console.WriteLine("Nincs rögzített ügyfél.");
                return;
            }

            foreach (var ugyfel in lista)
                Console.WriteLine(ugyfel);
        }

        static void UgyfelKeresesId()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            var ugyfel = Ugyfelek.UgyfelLekerdezIdAlapjan(id);

            if (ugyfel == null)
            {
                Console.WriteLine("Nincs ilyen ügyfél.");
                return;
            }

            Console.WriteLine(ugyfel);
        }

        static void UgyfelKeresesEmail()
        {
            Console.Write("Email részlet: ");
            string email = Console.ReadLine();

            var ugyfel = Ugyfelek.UgyfelLekerdezEmailAlapjan(email);

            if (ugyfel == null)
            {
                Console.WriteLine("Nincs találat.");
                return;
            }

            Console.WriteLine(ugyfel);
        }

        static void UgyfelModositas()
        {
            Console.Write("Módosítandó ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Új név: ");
            string name = Console.ReadLine();

            Console.Write("Új email: ");
            string email = Console.ReadLine();

            Console.Write("Új telefon: ");
            string phone = Console.ReadLine();

            Console.Write("Új cím: ");
            string address = Console.ReadLine();

            bool siker = Ugyfelek.UgyfelModositasaIdAlapjan(id, name, email, phone, address);
            Console.WriteLine(siker ? "✔ Sikeres módosítás" : "✖ Nincs ilyen ügyfél");
        }

        static void UgyfelTorles()
        {
            Console.Write("Törlendő ID: ");
            int id = int.Parse(Console.ReadLine());

            bool siker = Ugyfelek.UgyfelTorleseIdAlapjan(id);
            Console.WriteLine(siker ? "✔ Ügyfél törölve" : "✘ Nincs ilyen ügyfél");
        }

        static void UjDolgozo()
        {
            Console.Write("Név: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Telefon: ");
            string phone = Console.ReadLine();

            Console.Write("Munkakör: ");
            string position = Console.ReadLine();

            Dolgozok.UjDolgozoFelvesz(name, email, phone, position);
            Console.WriteLine("✔ Dolgozó felvéve");
        }

        static void OsszesDolgozo()
        {
            var lista = Dolgozok.OsszesDolgozoLekerdez();

            if (!lista.Any())
            {
                Console.WriteLine("Nincs rögzített dolgozó.");
                return;
            }

            foreach (var dolgozo in lista)
                Console.WriteLine(dolgozo);
        }

        static void DolgozoKeresesId()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            var dolgozo = Dolgozok.DolgozoLekerdezIdAlapjan(id);

            if (dolgozo == null)
            {
                Console.WriteLine("Nincs ilyen dolgozó.");
                return;
            }

            Console.WriteLine(dolgozo);
        }

        static void DolgozoKeresesEmail()
        {
            Console.Write("Email részlet: ");
            string email = Console.ReadLine();

            var dolgozo = Dolgozok.DolgozoLekerdezEmailAlapjan(email);

            if (dolgozo == null)
            {
                Console.WriteLine("Nincs találat.");
                return;
            }

            Console.WriteLine(dolgozo);
        }

        static void DolgozoModositas()
        {
            Console.Write("Módosítandó ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Új név: ");
            string name = Console.ReadLine();

            Console.Write("Új email: ");
            string email = Console.ReadLine();

            Console.Write("Új telefon: ");
            string phone = Console.ReadLine();

            Console.Write("Új munkakör: ");
            string position = Console.ReadLine();

            bool siker = Dolgozok.DolgozoModositasaIdAlapjan(id, name, email, phone, position);
            Console.WriteLine(siker ? "✔ Sikeres módosítás" : "✖ Nincs ilyen dolgozó");
        }

        static void DolgozoTorles()
        {
            Console.Write("Törlendő ID: ");
            int id = int.Parse(Console.ReadLine());

            bool siker = Dolgozok.DolgozoTorleseIdAlapjan(id);
            Console.WriteLine(siker ? "✔ Dolgozó törölve" : "✘ Nincs ilyen dolgozó");
        }


        static void UjRendeles()
        {
            Console.Write("Ügyfél ID: ");
            int ugyfelId = int.Parse(Console.ReadLine());

            Console.Write("Áru ID: ");
            int aruId = int.Parse(Console.ReadLine());

            Console.Write("Dolgozó ID: ");
            int dolgozoId = int.Parse(Console.ReadLine());

            Console.Write("Mennyiség: ");
            int mennyiseg = int.Parse(Console.ReadLine());

            Console.Write("Végösszeg: ");
            decimal vegosszeg = decimal.Parse(Console.ReadLine());

            Console.Write("Státusz: ");
            string statusz = Console.ReadLine();

            Rendelesek.UjRendelesFelvesz(
                ugyfelId,
                aruId,
                dolgozoId,
                DateTime.Now,
                mennyiseg,
                vegosszeg,
                statusz
            );

            Console.WriteLine("✔ Rendelés rögzítve");
        }

        static void OsszesRendeles()
        {
            var lista = Rendelesek.OsszesRendelesLekerdez();

            if (!lista.Any())
            {
                Console.WriteLine("Nincs rendelés.");
                return;
            }

            foreach (var r in lista)
                Console.WriteLine(r);
        }

        static void RendelesKeresesId()
        {
            Console.Write("Rendelés ID: ");
            int id = int.Parse(Console.ReadLine());

            var r = Rendelesek.RendelesLekerdezIdAlapjan(id);

            Console.WriteLine(r == null ? "Nincs ilyen rendelés." : r.ToString());
        }

        static void RendelesekUgyfelhez()
        {
            Console.Write("Ügyfél ID: ");
            int id = int.Parse(Console.ReadLine());

            var lista = Rendelesek.RendelelesekLekerdezUgyfelIdAlapjan(id);

            if (!lista.Any())
            {
                Console.WriteLine("Nincs rendelés ehhez az ügyfélhez.");
                return;
            }

            foreach (var r in lista)
                Console.WriteLine(r);
        }

        static void RendelesTorles()
        {
            Console.Write("Törlendő rendelés ID: ");
            int id = int.Parse(Console.ReadLine());

            bool siker = Rendelesek.RendelesTorleseIdAlapjan(id);
            Console.WriteLine(siker ? "✔ Rendelés törölve" : "✖ Nincs ilyen rendelés");
        }

        static void RendelesStatusz()
        {
            Console.Write("Rendelés ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Új státusz: ");
            string statusz = Console.ReadLine();

            bool siker = Rendelesek.RendelesStatuszModositasIdAlapjan(id, statusz);
            Console.WriteLine(siker ? "✔ Státusz frissítve" : "✖ Nincs ilyen rendelés");
        }
    }
}


