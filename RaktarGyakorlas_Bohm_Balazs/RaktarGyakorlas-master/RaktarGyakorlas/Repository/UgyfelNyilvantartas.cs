using RaktarGyakorlas.Modell;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RaktarGyakorlas.Repository
{
    public class UgyfelNyilvantartas
    {
        private readonly List<Ugyfel> ugyfelLista;

        public UgyfelNyilvantartas()
        {
            ugyfelLista = new List<Ugyfel>();
            Seeder();
        }

        public void Seeder()
        {
            var path = "Ugyfelek.csv";

            if (File.Exists(path))
            {
                var sorok = File.ReadAllLines(path);

                foreach (var sor in sorok)
                {
                    if (string.IsNullOrWhiteSpace(sor))
                        continue;

                    ugyfelLista.Add(new Ugyfel(sor));
                }

                return;
            }

            ugyfelLista.Add(new Ugyfel("Kiss Béla", "kiss.bela@email.hu", "06301234567", "Budapest"));
            ugyfelLista.Add(new Ugyfel("Nagy Anna", "nagy.anna@email.hu", "06701234567", "Szeged"));
            ugyfelLista.Add(new Ugyfel("Tóth Péter", "toth.peter@email.hu", "06201234567", "Debrecen"));
            ugyfelLista.Add(new Ugyfel("Szabó Eszter", "szabo.eszter@email.hu", "06301230000", "Pécs"));
            ugyfelLista.Add(new Ugyfel("Varga Gábor", "varga.gabor@email.hu", "06201112222", "Győr"));

            for (int i = 0; i < ugyfelLista.Count; i++)
            {
                ugyfelLista[i].Id = i + 1;
            }
        }

        public void UjUgyfelFelvesz(string name, string email, string phone, string address)
        {
            int newId = ugyfelLista.Any()
                ? ugyfelLista.Max(x => x.Id) + 1
                : 1;

            var ujUgyfel = new Ugyfel(name, email, phone, address)
            {
                Id = newId
            };

            ugyfelLista.Add(ujUgyfel);
        }

        public List<Ugyfel> OsszesUgyfelLekerdez()
        {
            return ugyfelLista;
        }

        public Ugyfel? UgyfelLekerdezIdAlapjan(int id)
        {
            return ugyfelLista.FirstOrDefault(x => x.Id == id);
        }

        public Ugyfel? UgyfelLekerdezEmailAlapjan(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return ugyfelLista.FirstOrDefault(x =>
                x.Email.Contains(email, StringComparison.OrdinalIgnoreCase));
        }

        public bool UgyfelTorleseIdAlapjan(int id)
        {
            var ugyfel = UgyfelLekerdezIdAlapjan(id);

            if (ugyfel == null)
                return false;

            ugyfelLista.Remove(ugyfel);
            return true;
        }

        public bool UgyfelModositasaIdAlapjan(int id, string name, string email, string phone, string address)
        {
            var ugyfel = UgyfelLekerdezIdAlapjan(id);

            if (ugyfel == null)
                return false;

            ugyfel.Name = name;
            ugyfel.Email = email;
            ugyfel.Phone = phone;
            ugyfel.Address = address;

            return true;
        }
    }
}

