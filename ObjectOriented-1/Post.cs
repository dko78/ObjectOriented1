using System;

namespace ObjectOriented_1
{
    public class Post
    {
        private int _vote; // Privatno polje za pohranu broja glasova.

        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public int Vote
        {
            get { return _vote; } // Omogućuje čitanje, ali ne i izravno mijenjanje glasova.
        }

        public Post(string title, string description)
        {
            Title = title;
            Description = description;
            CreatedAt = DateTime.Now;
            _vote = 0;
        }

        public void UpVote()
        {
            _vote++;
        }

        public void DownVote()
        {
            _vote--;
        }
    }

}


