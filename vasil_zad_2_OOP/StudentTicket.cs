using System;
using System.Collections.Generic;
using System.Text;

namespace vasil_zad_2_OOP
{
    internal class StudentTicket :Ticket
    {
        public string SchoolName { get; set; }

        public StudentTicket(string showName, decimal price, string scoolName) : base(showName, price)

        { 
        SchoolName = scoolName;
        }

        public void PrintStudentTicket()
        {
            PrintTicket();

            Console.WriteLine($"Uchilishte{SchoolName}");
        }
    }
}
