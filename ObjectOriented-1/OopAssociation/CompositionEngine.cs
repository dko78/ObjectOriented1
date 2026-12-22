using System;

public class Engine
{
    // public: ovu metodu mogu pozvati i druge klase, primjerice Car.
    // void: metoda ne vraća nikakvu vrijednost.
    // Start: naziv metode; prazne zagrade znače da ne prima argumente.
    public void Start()
    {
        // Ispisuje poruku kao primjer rada motora.
        Console.WriteLine("Motor je pokrenut.");
    }
}

public class Car
{
    // Kompozicija je odnos "ima": automobil ima motor.
    // private: polje je dostupno samo unutar klase Car.
    // readonly: nakon postavljanja u konstruktoru ne možemo mu dodijeliti drugi Engine.
    // Engine: tip objekta koji se čuva; _engine je naziv polja.
    // Polje čuva referencu na Engine objekt, a ne kopiju cijelog objekta.
    private readonly Engine _engine;

    public Car()
    {
        // Konstruktor se izvršava pri stvaranju novog Car objekta.
        // Stvara Engine objekt i sprema njegovu referencu u polje _engine.
        _engine = new Engine();
    }

    public void Start()
    {
        // Car koristi svoj Engine objekt i poziva njegovu Start metodu.
        _engine.Start();
        Console.WriteLine("Automobil je spreman.");
    }
}