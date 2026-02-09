using System;

namespace RaktarGyakorlas.Modell
{
    public class Aru
    {
        public Aru()
        {
        }

        public Aru(string row)
        {
            var values = row.Split(';');

            Id = int.Parse(values[0]);
            Title = values[1];
            Description = values[2];
            Price = decimal.Parse(values[3]);
        }

        public Aru(string title, string description, decimal price)
        {
            Title = title;
            Description = description;
            Price = price;
        }

        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"{Id}\t{Title}\t{Description}\t{Price} Ft";
        }
    }
}

