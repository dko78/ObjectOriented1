using System.Collections.Generic;

namespace ObjectOriented_1
{
    public class Customer
    {
        public int Id;
        public string Name;

        public readonly List<Order> Orders = new List<Order>();//lista objekata Orders, uvijek incijaliziraj sa empty list

        //contol+k Control + C kometar

        //constructor, ctor tab
     
        public Customer(int id)
            //:this()//kad se pozove kontruktor prvo se pozove kontruktor bez parametara.
        {
            this.Id = id;   
        }

        public Customer(int id, string name)
            :this(id)
        {           
            this.Name = name;
        }

        public void Promote()
        {
           // Orders = new List<Order>(); e ne moze jer je gore readonly, alimozež kod konstruktor
        }
    }
}
