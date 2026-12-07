using System;
using System.Collections.Generic;
using System.Text;

namespace vasko_zad_1
{
    internal class Robot
    {
        public string Name { get; set; }

        public Robot(string name)
        {
            Name = name;
        }
        public void introduce()
        {
            Console.WriteLine($"Az sum robot{Name}.");

        }



    }

}