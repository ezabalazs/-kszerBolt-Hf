using RaktarGyakorlas.Modell;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RaktarGyakorlas.Repository
{
    public class RendelesNyilvantartas
    {
        private readonly List<Rendeles> rendelesLista;

        public RendelesNyilvantartas()
        {
            rendelesLista = new List<Rendeles>();
            Seeder();
        }

        public void Seeder()
        {
            var path = "rendelesek.csv";

            if (File.Exists(path))
            {
                var sorok = File.ReadAllLines(path);

                foreach (var sor in sorok)
                {
                    if (string.IsNullOrWhiteSpace(sor))
                        continue;

                    rendelesLista.Add(new Rendeles(sor));
                }

                return;
            }

            rendelesLista.Add(new Rendeles(1, 1, 1, new DateTime(2026, 02, 01), 1, 49999, "Folyamatban"));
            rendelesLista.Add(new Rendeles(2, 2, 2, new DateTime(2026, 02, 02), 2, 59998, "Teljesítve"));
            rendelesLista.Add(new Rendeles(3, 3, 3, new DateTime(2026, 02, 03), 1, 39999, "Folyamatban"));
            rendelesLista.Add(new Rendeles(4, 4, 4, new DateTime(2026, 02, 04), 3, 44997, "Lemondva"));
            rendelesLista.Add(new Rendeles(5, 5, 5, new DateTime(2026, 02, 05), 1, 14999, "Teljesítve"));

            for (int i = 0; i < rendelesLista.Count; i++)
            {
                rendelesLista[i].Id = i + 1;
            }
        }

        public void UjRendelesFelvesz(int ugyfelId, int aruId, int dolgozoId, DateTime datum, int mennyiseg, decimal vegosszeg, string statusz)
        {
            int newId = rendelesLista.Any()
                ? rendelesLista.Max(x => x.Id) + 1
                : 1;

            var uj = new Rendeles(ugyfelId, aruId, dolgozoId, datum, mennyiseg, vegosszeg, statusz)
            {
                Id = newId
            };

            rendelesLista.Add(uj);
        }

        public List<Rendeles> OsszesRendelesLekerdez()
        {
            return rendelesLista;
        }

        public Rendeles? RendelesLekerdezIdAlapjan(int id)
        {
            return rendelesLista.FirstOrDefault(x => x.Id == id);
        }

        public List<Rendeles> RendelelesekLekerdezUgyfelIdAlapjan(int ugyfelId)
        {
            return rendelesLista.Where(x => x.UgyfelId == ugyfelId).ToList();
        }

        public bool RendelesTorleseIdAlapjan(int id)
        {
            var rendeles = RendelesLekerdezIdAlapjan(id);

            if (rendeles == null)
                return false;

            rendelesLista.Remove(rendeles);
            return true;
        }

        public bool RendelesStatuszModositasIdAlapjan(int id, string ujStatusz)
        {
            var rendeles = RendelesLekerdezIdAlapjan(id);

            if (rendeles == null)
                return false;

            rendeles.Statusz = ujStatusz;
            return true;
        }
    }
}
