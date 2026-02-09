using RaktarGyakorlas.Modell;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RaktarGyakorlas.Repository
{
    public class AruNyilvantartas
    {
        private readonly List<Aru> aruLista;

        public AruNyilvantartas()
        {
            aruLista = new List<Aru>();
            Seeder();
        }

        public void Seeder()
        {
            var path = @"c:\adat\ekszerek.csv";

            if (File.Exists(path))
            {
                var sorok = File.ReadAllLines(path);

                foreach (var sor in sorok)
                {
                    if (string.IsNullOrWhiteSpace(sor))
                        continue;

                    aruLista.Add(new Aru(sor));
                }

                return; 
            }

            aruLista.Add(new Aru("Aranygyűrű", "Kézzel készített arany gyűrű", 49999));
            aruLista.Add(new Aru("Ezüst nyaklánc", "Finom ezüst lánc", 29999));
            aruLista.Add(new Aru("Gyöngy nyakék", "Természetes gyöngyökkel", 39999));
            aruLista.Add(new Aru("Karkötő", "Elegáns karkötő", 19999));
            aruLista.Add(new Aru("Fülbevaló", "Minimalista fülbevaló", 14999));


            for (int i = 0; i < aruLista.Count; i++)
            {
                aruLista[i].Id = i + 1;
            }
        }

        public void UjAruFelvesz(string title, string description, decimal price)
        {
            int newId = aruLista.Any()
                ? aruLista.Max(x => x.Id) + 1
                : 1;

            var ujAru = new Aru(title, description, price)
            {
                Id = newId
            };

            aruLista.Add(ujAru);
        }

        public List<Aru> OsszesAruLekerdez()
        {
            return aruLista;
        }

        public Aru? AruLekerdezIdAlapjan(int id)
        {
            return aruLista.FirstOrDefault(x => x.Id == id);
        }

        public Aru? AruLekerdezTitleAlapjan(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return null;

            return aruLista.FirstOrDefault(x =>
                x.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        }

        public bool AruTorleseIdAlapjan(int id)
        {
            var aru = AruLekerdezIdAlapjan(id);

            if (aru == null)
                return false;

            aruLista.Remove(aru);
            return true;
        }

        public bool AruModositasaIdAlapjan(int id, string title, string description, decimal price)
        {
            var aru = AruLekerdezIdAlapjan(id);

            if (aru == null)
                return false;

            aru.Title = title;
            aru.Description = description;
            aru.Price = price;

            return true;
        }
    }
}

