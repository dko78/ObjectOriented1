using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using ObjectOriented_1.OopAssociation;
using ObjectOriented_1.taskInheritance;
using ObjectOriented_1.taskPolimorfism;

namespace ObjectOriented_1
{ 
    internal partial class Program
    {
        static void Main(string[] args)
        {
            // DbCommand koristi DbConnection apstrakciju; ponašanje Open/Close
            // bira se prema tipu veze koji predamo (polimorfizam).
            var sqlCommand = new DbCommand(
                new SqlConnection("SQL connection string"),
                "SELECT * FROM Customers");
            sqlCommand.Execute();

            var oracleCommand = new DbCommand(
                new OracleConnection("Oracle connection string"),
                "SELECT * FROM Customers");
            oracleCommand.Execute();

            // var person = Person.Parse("John");
            //person.Name = "Test";
            // person.Introduce("Dalibor");
            var text = new Text();
            text.With = 100;
            text.Copy();

            var dbmigrator = new DBMigrator(new Logger());//umjesto preko varijable moze i ovako

            var logger = new Logger();
            var installer = new Installer(logger);//preko varijable


            dbmigrator.Migrate();
            installer.Install();

            Customer customer = new Customer(1, "Dabac");
            
                customer.Orders.Add(new Order());//reference type
                customer.Orders.Add(new Order());//reference type

                Console.WriteLine("Count orders of customer {0}", customer.Orders.Count);

                Console.WriteLine(customer.Id);
                Console.WriteLine(customer.Name);
          //privat
            //var person = new Person();
            //person.Birthdate = new DateTime(1982,1,1);
            //Console.WriteLine(person.Age);
            var person = new Person(new DateTime(1982, 1, 1));
            Console.WriteLine(person.Age);

            var osoba = new Osoba(new DateTime(2000, 12, 9));
            osoba.Name = "Dalibor";

            Console.WriteLine("Drugi primjer klase Osoba Ime:{0}", osoba.Name);
            Console.WriteLine("Drugi primjer klase Osoba rođendan:{0}",osoba.Birthdate);
            Console.WriteLine("Drugi primjer klase Osoba godine:{0}", osoba.Age);

            //indexers
            var list = new List<int>();
            //list[0] = 1;
            //var cookie = new HttpCookie();
            //cookie.Expire = DateTime.Today.AddDays(5);

            //cookie["name"] = "Mosh";
            //cookie.SetItem("name", "Mosh");

            //var name = cookie["name"];
            //var name = cookie.GetItem("name");
            // indexer u kalsi se moze ovako definirati
            //    public string this[string key]
            //{
            //    get { return GetItem(key); }
            //    set { SetItem(key, value); }
            //}

            var cookie = new HttpCookie();
            cookie["name"] = "Dalibor";
            Console.WriteLine(cookie["name"]);

            //vjezbe
            //1
            var stopwatch = new Stopwatch();

            stopwatch.Start();                    // Pokreće mjerenje
            System.Threading.Thread.Sleep(1000); // Simulira posao od jedne sekunde
            stopwatch.Stop();                     // Zaustavlja mjerenje

            Console.WriteLine($"Izmjereno trajanje: {stopwatch.Duration.TotalSeconds:F2} sekundi");
            //primjer 2
            var brojevi = new List<int>();
            var primBrojevi = new List<int>();
        

            stopwatch.Start();

            for (int i = 1; i <= 100; i++)
            {
                brojevi.Add(i);
            }

            foreach (int broj in brojevi)
            {
                if (JePrim(broj))
                {
                    primBrojevi.Add(broj);
                }
            }

            stopwatch.Stop();

            Console.WriteLine("Prim brojevi od 1 do 100:");

            foreach (int broj in primBrojevi)
            {
                Console.Write($"{broj} ");
            }

            Console.WriteLine();
            Console.WriteLine($"Trajanje: {stopwatch.Duration.TotalMilliseconds:F3} ms");

            bool JePrim(int broj)
            {
                if (broj < 2)
                {
                    return false;
                }

                for (int djelitelj = 2; djelitelj * djelitelj <= broj; djelitelj++)
                {
                    if (broj % djelitelj == 0)
                    {
                        return false;
                    }
                }

                return true;
            }



            //vjezba 2
            // Stvara novi Post objekt i poziva njegov konstruktor.
            var post = new Post("Učim C#", "Moja prva StackOverflow objava.");

            post.UpVote();   // Povećava broj glasova za 1.
            post.UpVote();   // Povećava broj glasova za još 1.
            post.UpVote();   // Povećava broj glasova za još 1.
            post.DownVote(); // Smanjuje broj glasova za 1.

            // Ispisuje propertyje objekta i trenutačni broj glasova.
            Console.WriteLine($"Naslov: {post.Title}");
            Console.WriteLine($"Opis: {post.Description}");
            Console.WriteLine($"Kreirano: {post.CreatedAt}");
            Console.WriteLine($"Glasovi: {post.Vote}");

        }

       

        static void UsePoits()
        {
            try
            {
                Point point = new Point(0, 0);
                point.Move(new Point(40, 60));
                Console.WriteLine("Point is at {0}, {1}", point.X, point.Y);

                point.Move(100, 200);
                Console.WriteLine("Point is at {0}, {1}", point.X, point.Y);
            }
            catch (Exception)
            {

                Console.WriteLine("Neočekivana pogreška!");
            }
        
        }

        static void UseParams()
        {
            Calculator calc = new Calculator();
            Console.WriteLine(calc.Add(1, 2));
            Console.WriteLine(calc.Add(1, 2, 3, 4));//zato koristiš param kayword
            Console.WriteLine(calc.Add(new int[] { 1, 2 }));//možeš i array
        }
    }
}
