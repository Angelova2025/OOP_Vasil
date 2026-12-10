using System;
using System.Collections.Generic;
using System.Text;

namespace vasil_interface
{
    class Cat : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("Mql!");

        }
    }
}
