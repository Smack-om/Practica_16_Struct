using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order_16_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ord1 = new Order (1001, 1500.50m);
            var ord2 = ord1;
            ord2.Total = 2000.00m;
            Console.WriteLine(ord1.Total);

        }
    }
}
