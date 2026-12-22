using System;

namespace ObjectOriented_1.Inheritance
{
    public class Vehicle
    {
        private string _registrationNumber;

        public Vehicle()
        {
            Console.WriteLine("Vehicle se inijalizira, created without registration number.");
        }

        public Vehicle(string registrationNumber)
        {
            _registrationNumber = registrationNumber;
            Console.WriteLine("Vehicle se inijalizira.{0}", registrationNumber);
        }
    }
}
