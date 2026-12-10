using System;
using System.Collections.Generic;
using System.Text;

namespace Vasil_interface_4
{
     class RegularTicket : ITicket
    {
        public int CalculatePrice(int count)
        {  return count * 12; }
    }
}
