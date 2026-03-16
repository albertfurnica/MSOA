using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace lab3msoa
{
    internal enum Categorie
    {
        Familie,
        Prieteni,
        Colegi,
        Altele
    }
    class Persoana
    {
        [Description("Numele complet al persoanei"), Category("Date personale")]
        public string Nume { get; }
        [Description("Numele complet al persoanei"), Category("Date personale")]
        public DateTime DataNasterii { get; }
        [Description("Numele complet al persoanei"), Category("Date personale")]
        public string Telefon { get; }
        [Description("Numele complet al persoanei"), Category("Date personale")]
        public string Email { get; }
        [Description("Numele complet al persoanei"), Category("Date personale")]
        public string Adresa { get; }
        [Description("Numele complet al persoanei"), Category("Date personale")]
        public Categorie Categorie { get; }
        [Description("Numele complet al persoanei"), Category("Date personale")]
        public int Varsta { get; }

        public Persoana(string nume, DateTime dataNasterii, string telefon,
            string email, string adresa, Categorie categorie, int varsta)
        {
            Nume = nume;
            DataNasterii = dataNasterii;
            Telefon = telefon;
            Email = email;
            Adresa = adresa;
            Categorie = categorie;
            Varsta = varsta;
        }

        public static int calculareVarsta(DateTime dataNasterii)
        {
            var today = DateTime.Today;
            int age = today.Year - dataNasterii.Year;

            if (dataNasterii.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
    }
}
