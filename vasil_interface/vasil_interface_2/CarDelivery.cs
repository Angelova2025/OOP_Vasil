using System;
using System.Collections.Generic;
using System.Text;

namespace vasil_interface_2
{
     class CarDelivery : IDelivery
    {
        public void Deliver(string adress)
        {
            Console.WriteLine($"Dostavka s avtomobil do{adress}");

        }
    }
}
