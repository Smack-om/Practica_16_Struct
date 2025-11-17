using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileAccess_16_3
{
    [Flags]
    public enum FileAccess { None = 0, Read = 1 << 0, Write = 1 << 1, Execute = 1 << 2 }
    internal class Program
    {
        static void Main(string[] args)
        {
            var file = new File { Permissions = FileAccess.Read | FileAccess.Write };
            Console.WriteLine(file.CanRead());
            Console.WriteLine(file.CanWrite());

        }
    }
}
