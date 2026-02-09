using System;

namespace RaktarGyakorlas.Modell
{
    public class Dolgozo
    {
        public Dolgozo()
        {
        }

        public Dolgozo(string row)
        {
            var values = row.Split(';');

            Id = int.Parse(values[0]);
            Name = values[1];
            Email = values[2];
            Phone = values[3];
            Position = values[4];
        }

        public Dolgozo(string name, string email, string phone, string position)
        {
            Name = name;
            Email = email;
            Phone = phone;
            Position = position;
        }

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Id}\t{Name}\t{Email}\t{Phone}\t{Position}";
        }
    }
}
