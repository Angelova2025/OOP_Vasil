using System;
using System.Collections.Generic;
using System.Text;

namespace Vasil_zad3
{
    internal class Dragon : Character
    {
        public Dragon(string name) : base(name)
        {

        }
        public override void Speak()
        {
            Console.WriteLine($"{Name}: Pazete si shapkite she bulvam ogun!");
        }

    }
}
