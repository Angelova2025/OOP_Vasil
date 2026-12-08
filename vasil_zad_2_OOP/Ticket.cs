using System;
using System.Collections.Generic;
using System.Text;

namespace vasil_zad_2_OOP
{
    internal class Ticket
    {
        public string ShowName {  get; set; }

        public decimal Price { get; set; }

        public Ticket(string showName, decimal price)
        {
            ShowName = showName;
            Price = price;
        }
    
        public void PrintTicket()
        {
            Console.WriteLine($"Projekciq:{ShowName}");
            Console.WriteLine($"Cena:{Price:F2} evro");


        }
    
    
    
    
    
    
    }



}
