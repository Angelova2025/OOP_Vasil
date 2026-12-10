using System;
using System.Collections.Generic;
using System.Text;

namespace Vasil_interface_4
{
    class StudentTicket : ITicket

    {
        public int CalculatePrice(int count)
        {
            return count * 8;
        }
    }
}
