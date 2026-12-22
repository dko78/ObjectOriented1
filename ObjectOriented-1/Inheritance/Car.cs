using System;

namespace ObjectOriented_1.Inheritance
{
    public class Car : Vehicle
    {
        public Car(string registrationNumber)
            // base poziva konstruktor osnovne klase Vehicle i prosljeđuje mu registracijski broj.
            // Time se vrijednost inicijalizira u privatnom polju _registrationNumber u Vehicle klasi.
            : base(registrationNumber)
        {
            //incijaliziraj polja specifična za car klasu, ako ih ima
            Console.WriteLine("Car se inijalizira.{0}", registrationNumber);
        }
    }
}
