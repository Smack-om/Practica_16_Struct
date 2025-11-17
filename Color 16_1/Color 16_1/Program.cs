using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Color_16_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var c1 = new Color(255, 128, 0);
            var c2 = c1;
            c2.R = 100;
            Console.WriteLine(c1); // RGB(255, 128, 0)
            Console.WriteLine(c2); // RGB(100, 128, 0)

        }
    }
}
