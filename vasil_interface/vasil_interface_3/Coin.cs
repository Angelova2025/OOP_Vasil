using System;
using System.Collections.Generic;
using System.Text;

namespace vasil_interface_3
{
    class Coin : IReward

    {
        public int GetPoints()
        {
            return 5;
        }
    }
}
