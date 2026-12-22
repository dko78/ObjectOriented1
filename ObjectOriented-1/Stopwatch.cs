using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;

namespace ObjectOriented_1
{
//    Design a class called Stopwatch.The job of this class is to simulate a stopwatch.It should
//provide two methods: Start and Stop.We call the start method first, and the stop method next.
//Then we ask the stopwatch about the duration between start and stop. Duration should be a
//value in TimeSpan.Display the duration on the console.
//We should also be able to use a stopwatch multiple times.So we may start and stop it and then
//start and stop it again. Make sure the duration value each time is calculated properly.
//We should not be able to start a stopwatch twice in a row (because that may overwrite the initial
//start time). So the class should throw an InvalidOperationException if its started twice.
//1
//Educational tip: The aim of this exercise is to make you understand that a class should be
//always in a valid state.We use encapsulation and information hiding to achieve that.The class
//should not reveal its implementation detail.It only reveals a little bit, like a blackbox.From the
//outside, you should not be able to misuse a class because you shouldn’t be able to see the
//implementation detail.
    public class Stopwatch                 // Definira klasu nazvanu Stopwatch.
    {
        private DateTime _startTime;       // Privatno polje: pamti kada je mjerenje počelo.
        private bool _isRunning;           // Privatno polje: pamti radi li sat.

        public TimeSpan Duration { get; private set; }
        // Property za trajanje. Svi ga mogu pročitati (get),
        // ali ga može promijeniti samo ova klasa (private set).

        public void Start()                // Javna metoda za pokretanje sata; ne vraća vrijednost.
        {
            if (_isRunning)                // Provjerava radi li sat već.
            {
                throw new InvalidOperationException(
                    "Stopwatch is already running."); // Prekida metodu i javlja grešku.
            }

            _startTime = DateTime.UtcNow;  // Sprema trenutačno vrijeme kao početak mjerenja.
            Duration = TimeSpan.Zero;      // Briše prethodno izmjereno trajanje.
            _isRunning = true;             // Označava da sat sada radi.
        }

        public void Stop()                 // Javna metoda za zaustavljanje sata.
        {
            if (!_isRunning)               // Provjerava radi li sat.
            {
                throw new InvalidOperationException(
                    "Stopwatch is not running."); // Javlja grešku ako sat nije pokrenut.
            }

            Duration = DateTime.UtcNow - _startTime;
            // Oduzima početno vrijeme od trenutačnog i sprema rezultat.

            _isRunning = false;            // Označava da je sat zaustavljen.
        }
    }
}
