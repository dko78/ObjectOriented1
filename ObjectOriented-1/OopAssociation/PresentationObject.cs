using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOriented_1.OopAssociation
{
    public class PresentationObject
    {
        public int With { get; set; }
        public int Height { get; set; }

        public void Copy()
        {
            Console.WriteLine("Object kopiran");
        }
        public void Duplicate()
        {
            Console.WriteLine("Object dupliciran"); 
        }
    }

}
