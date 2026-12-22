using System;
using System.Collections.Generic;

namespace ObjectOriented_1.taskInheritance
{
    // Stog pohranjuje elemente prema pravilu LIFO:
    // zadnji dodani element prvi se uklanja.
    public class Stack
    {
        // Ovdje čuvamo elemente stoga. Tip object omogućuje pohranu različitih tipova.
        // readonly sprječava zamjenu same liste nakon njezina stvaranja.
        private readonly List<object> _items = new List<object>();

        public void Push(object obj)
        {
            // Ne dopuštamo null, kako bi svaki spremljeni element bio valjan objekt.
            if (obj == null)
                throw new InvalidOperationException("Cannot push null onto the stack.");

            // Novi element dodaje se na kraj liste, koji predstavlja vrh stoga.
            _items.Add(obj);
        }

        public object Pop()
        {
            // Iz praznog stoga nema elementa za uklanjanje.
            if (_items.Count == 0)
                throw new InvalidOperationException("Cannot pop from an empty stack.");

            // Posljednji element u listi je vrh stoga (LIFO).
            int topIndex = _items.Count - 1;
            object topItem = _items[topIndex];

            // Uklonimo element s vrha, pa ga vratimo pozivatelju.
            _items.RemoveAt(topIndex);
            return topItem;
        }

        public void Clear()
        {
            // Uklanja sve elemente; nakon toga stog je prazan.
            _items.Clear();
        }
    }
}
