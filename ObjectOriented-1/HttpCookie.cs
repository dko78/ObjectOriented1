using System.Collections.Generic;

namespace ObjectOriented_1
{
    public class HttpCookie
    {
        //key value pair, dictonary-hash table, brzo po ključu dohvati object
        //lista ako po indexu
        private readonly Dictionary<string, string> _cookies;
        //konstruktor
        public HttpCookie()
        {
            _cookies = new Dictionary<string, string>();
        }

        public string this[string key]
        {
            get { return _cookies[key]; }
            set { _cookies[key] = value; }
        }

        //da nemaš indexer morao bi 2 metode
        //public string GetItem(string key)
        //{

        //}

        //public string SetItem(string key, string value)
        //{ }
    }
}
