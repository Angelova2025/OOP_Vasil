using System;
using System.Collections.Generic;
using System.Text;

namespace Vasil_zad3
{
    internal class Wizard : Character
    {
        public Wizard(string name) : base(name) { }
        public override void Speak()
        {
            Console.WriteLine($"{Name} lunen luch pokaji ni putq!");
        }
    }
}
