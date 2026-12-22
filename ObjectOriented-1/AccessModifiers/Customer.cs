using System;
namespace ObjectOriented_1.AccessModifiers
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public void Promote()
        {
            var rating = Calculate(false);
            if (rating == 0)
            {
                Console.WriteLine("Promoted to level 1");
            }
            else
            {
                Console.WriteLine("Promoted to level 2");
            }
        }

        private int Calculate(bool excludeOrders)
        {
            return 0;
        }
    }
}
