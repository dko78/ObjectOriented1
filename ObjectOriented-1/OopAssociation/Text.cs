using System;
using ObjectOriented_1.OopAssociation;

namespace ObjectOriented_1
{ 
    internal partial class Program
    {
        // association
        public class Text : PresentationObject
        {
            public int FontSize { get; set; }
            public string FontName { get; set; }

            public void AddHyperlink(string url)
            {
                Console.WriteLine("Hyperlink added: " + url);
            }

        }
    }
}
