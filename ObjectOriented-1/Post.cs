using System;
using System.Web.UI.WebControls;

namespace ObjectOriented_1
{

//    Exercise 2: Design a StackOverflow Post
//Design a class called Post.This class models a StackOverflow post.It should have properties
//for title, description and the date/time it was created.We should be able to up-vote or down-vote
//a post.We should also be able to see the current vote value.In the main method, create a post,
//up-vote and down-vote it a few times and then display the the current vote value.
//In this exercise, you will learn that a StackOverflow post should provide methods for up-voting
//and down-voting.You should not give the ability to set the Vote property from the outside,
//because otherwise, you may accidentally change the votes of a class to 0 or to a random
//number.And this is how we create bugs in our programs. The class should always protect its
//state and hide its implementation detail.
//Educational tip: The aim of this exercise is to help you understand that classes should
//encapsulate data AND behaviour around that data. Many developers (even those with years of
//experience) tend to create classes that are purely data containers, and other classes that are
//purely behaviour (methods) providers. This is not object-oriented programming. This is
//procedural programming. Such programs are very fragile. Making a change breaks many parts
//of the code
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


