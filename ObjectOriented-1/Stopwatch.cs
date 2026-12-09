using System;

namespace ObjectOriented_1
{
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
