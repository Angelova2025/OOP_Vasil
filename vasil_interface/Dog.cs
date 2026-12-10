using System;
using System.Collections.Generic;
using System.Text;

namespace vasil_interface
{
     class Dog : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("Bau!");

        }
    }
}
