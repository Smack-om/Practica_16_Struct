using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Temperature_16_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var w1 = new Weather ( "Москва", 22.5 );
            var w2 = new Weather("Сочи", null);
            Console.WriteLine(w1); 
            Console.WriteLine(w2); 
            Console.WriteLine(w2.Temperature ?? -999); 

        }
    }
}
