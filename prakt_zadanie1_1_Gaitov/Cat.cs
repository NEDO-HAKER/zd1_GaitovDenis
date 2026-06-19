using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt_zadanie1_1_Gaitov
{
    class Cat
    {
        private string name;

        private double ves;

        
        public double Ves
        {
            get { return ves; }
            set { ves = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Cat(string catname)
        {
            Name = catname;
        }



        public void Meow()
        {
            Console.WriteLine($"{name}: Мяуу");
        }
    }
}
