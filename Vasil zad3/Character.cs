using System;
using System.Collections.Generic;
using System.Text;

namespace Vasil_zad3
{
    internal class Character
    {
        public string Name { get; set; }    
        public Character(string name)
        {
            Name = name;
        }
        public virtual void Speak()
        {
            Console.WriteLine($"{Name}Gotov sum za priklucheniq!");

        }
    }
}
