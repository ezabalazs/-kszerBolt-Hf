using System;
using System.Globalization;

namespace RaktarGyakorlas.Modell
{
    public class Rendeles
    {
        public Rendeles()
        {
        }

        public Rendeles(string row)
        {
            var values = row.Split(';');

            Id = int.Parse(values[0]);
            UgyfelId = int.Parse(values[1]);
            AruId = int.Parse(values[2]);
            DolgozoId = int.Parse(values[3]);

            Datum = DateTime.ParseExact(values[4], "yyyy-MM-dd", CultureInfo.InvariantCulture);

            Mennyiseg = int.Parse(values[5]);
            Vegosszeg = decimal.Parse(values[6], CultureInfo.InvariantCulture);
            Statusz = values[7];
        }

        public Rendeles(int ugyfelId, int aruId, int dolgozoId, DateTime datum, int mennyiseg, decimal vegosszeg, string statusz)
        {
            UgyfelId = ugyfelId;
            AruId = aruId;
            DolgozoId = dolgozoId;
            Datum = datum;
            Mennyiseg = mennyiseg;
            Vegosszeg = vegosszeg;
            Statusz = statusz;
        }

        public int Id { get; set; }
        public int UgyfelId { get; set; }
        public int AruId { get; set; }
        public int DolgozoId { get; set; }
        public DateTime Datum { get; set; }
        public int Mennyiseg { get; set; }
        public decimal Vegosszeg { get; set; }
        public string Statusz { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Id}\tUgyfel:{UgyfelId}\tAru:{AruId}\tDolgozo:{DolgozoId}\t{Datum:yyyy-MM-dd}\tDb:{Mennyiseg}\t{Vegosszeg} Ft\t{Statusz}";
        }
    }
}
