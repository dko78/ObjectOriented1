using System;

namespace ObjectOriented_1
{
    public class Post
    {
        private int _vote; // Privatno polje: pohranjuje broj glasova.
                           // Kod izvan klase ne može ga izravno mijenjati.

        public string Title { get; private set; }       // Naslov; izvana se može čitati,
                                                        // ali ga može mijenjati samo klasa Post.
        public string Description { get; private set; } // Opis objave.
        public DateTime CreatedAt { get; private set; } // Datum i vrijeme stvaranja.

        public int Vote // Property za čitanje trenutačnog broja glasova.
        {
            get { return _vote; } // Vraća vrijednost spremljenu u privatnom polju.
        }

        // Konstruktor: poziva se kad se napravi novi Post objekt.
        // Prima naslov i opis kao parametre.
        public Post(string title, string description)
        {
            Title = title;               // Sprema naslov.
            Description = description;   // Sprema opis.
            CreatedAt = DateTime.Now;    // Sprema trenutačni datum i vrijeme.
            _vote = 0;                   // Novi post počinje s nula glasova.
        }

        public void UpVote() // Metoda za povećanje broja glasova.
        {
            _vote++; // Isto kao: _vote = _vote + 1;
        }

        public void DownVote() // Metoda za smanjenje broja glasova.
        {
            _vote--; // Isto kao: _vote = _vote - 1;
        }

    }
}


