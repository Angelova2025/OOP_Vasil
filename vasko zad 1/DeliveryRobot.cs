using System;
using System.Collections.Generic;
using System.Text;

namespace vasko_zad_1
{
    internal class DeliveryRobot :
        Robot
    
    {
        public DeliveryRobot(string name) : base(name) 
        {
    
        }
        public void DeliverTO(int room)
        {
            Console.WriteLine($"Dostavih knigata v staqta{room}");


        }



    }

}
