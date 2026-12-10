using System;
using System.Collections.Generic;
using System.Text;

namespace vasil_interface_2
{
    class BicycleDelivery : IDelivery 
    {
        public void Deliver(string adress)
        {
            Console.WriteLine($"Dostavka s velosiped do{adress}");

        }
        

    }

}
