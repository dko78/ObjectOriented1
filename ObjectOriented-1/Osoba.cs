using System;

namespace ObjectOriented_1
{
    public class Osoba
    {
        public string Name { get; set; }
        public string Username { get; set; }
        //DatumRodenja nema set, pa nakon stvaranja osobe ne možeš ga promijeniti. Godine je samo za čitanje i računa dob prema današnjem datumu svaki put kad mu pristupiš.
        public DateTime Birthdate { get; }// Postavlja se u konstruktoru i ne može se mijenjati izvana

        public Osoba(DateTime birthdate)
        {
            Birthdate = birthdate;
        }
       
        public int Age//    Izračunava se svaki put kad se pročita.
        {
            get
            {
                var today = DateTime.Today;
                var years = today.Year - Birthdate.Year;

                if (Birthdate.Date > today.AddYears(-years))
                {
                    years--;
                }

                return years;
            }
        }
    }
}
