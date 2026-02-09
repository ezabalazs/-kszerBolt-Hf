using RaktarGyakorlas.Modell;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RaktarGyakorlas.Repository
{
    public class DolgozoNyilvantartas
    {
        private readonly List<Dolgozo> dolgozoLista;

        public DolgozoNyilvantartas()
        {
            dolgozoLista = new List<Dolgozo>();
            Seeder();
        }

        public void Seeder()
        {
            var path = "dolgozok.csv";

            if (File.Exists(path))
            {
                var sorok = File.ReadAllLines(path);

                foreach (var sor in sorok)
                {
                    if (string.IsNullOrWhiteSpace(sor))
                        continue;

                    dolgozoLista.Add(new Dolgozo(sor));
                }

                return;
            }


            dolgozoLista.Add(new Dolgozo("Kovács László", "kovacs.laszlo@ceg.hu", "06301110000", "Eladó"));
            dolgozoLista.Add(new Dolgozo("Nagy Júlia", "nagy.julia@ceg.hu", "06702220000", "Ékszerész"));
            dolgozoLista.Add(new Dolgozo("Tóth András", "toth.andras@ceg.hu", "06203330000", "Raktáros"));
            dolgozoLista.Add(new Dolgozo("Szabó Katalin", "szabo.katalin@ceg.hu", "06304440000", "Üzletvezető"));
            dolgozoLista.Add(new Dolgozo("Varga Péter", "varga.peter@ceg.hu", "06205550000", "Pénztáros"));

            for (int i = 0; i < dolgozoLista.Count; i++)
            {
                dolgozoLista[i].Id = i + 1;
            }
        }

        public void UjDolgozoFelvesz(string name, string email, string phone, string position)
        {
            int newId = dolgozoLista.Any()
                ? dolgozoLista.Max(x => x.Id) + 1
                : 1;

            var uj = new Dolgozo(name, email, phone, position)
            {
                Id = newId
            };

            dolgozoLista.Add(uj);
        }

        public List<Dolgozo> OsszesDolgozoLekerdez()
        {
            return dolgozoLista;
        }

        public Dolgozo? DolgozoLekerdezIdAlapjan(int id)
        {
            return dolgozoLista.FirstOrDefault(x => x.Id == id);
        }

        public Dolgozo? DolgozoLekerdezEmailAlapjan(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return dolgozoLista.FirstOrDefault(x =>
                x.Email.Contains(email, StringComparison.OrdinalIgnoreCase));
        }

        public bool DolgozoTorleseIdAlapjan(int id)
        {
            var dolgozo = DolgozoLekerdezIdAlapjan(id);

            if (dolgozo == null)
                return false;

            dolgozoLista.Remove(dolgozo);
            return true;
        }

        public bool DolgozoModositasaIdAlapjan(int id, string name, string email, string phone, string position)
        {
            var dolgozo = DolgozoLekerdezIdAlapjan(id);

            if (dolgozo == null)
                return false;

            dolgozo.Name = name;
            dolgozo.Email = email;
            dolgozo.Phone = phone;
            dolgozo.Position = position;

            return true;
        }
    }
}
