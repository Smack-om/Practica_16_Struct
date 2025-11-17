using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileAccess_16_3
{
    internal struct File
    {
        public FileAccess Permissions;

        public bool CanRead()
        {
            return (Permissions & FileAccess.Read) != 0;
        }
        public bool CanWrite()
        {
            return (Permissions & FileAccess.Write) != 0;
        }
    }
}
