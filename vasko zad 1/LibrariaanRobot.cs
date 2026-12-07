using System;
using System.Collections.Generic;
using System.Text;

namespace vasko_zad_1
{
    
    internal class LibrarianRobot :
            Robot
    {
        public LibrarianRobot(string name) : base(name) 
        {

        }
        public void FinBook(string title )
        {
            Console.WriteLine($"Namerih knigata{title}");
        }

    }
}
