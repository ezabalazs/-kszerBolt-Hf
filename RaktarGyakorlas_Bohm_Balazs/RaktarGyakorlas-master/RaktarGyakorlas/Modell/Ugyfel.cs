using System;

namespace RaktarGyakorlas.Modell
{
    public class Ugyfel
    {
        public Ugyfel()
        {
        }

        public Ugyfel(string row)
        {
            var values = row.Split(';');

            Id = int.Parse(values[0]);
            Name = values[1];
            Email = values[2];
            Phone = values[3];
            Address = values[4];
        }

        public Ugyfel(string name, string email, string phone, string address)
        {
            Name = name;
            Email = email;
            Phone = phone;
            Address = address;
        }

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Id}\t{Name}\t{Email}\t{Phone}\t{Address}";
        }
    }
}
