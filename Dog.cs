using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML_Animal
{
    public class Dog : Animal
    {
        public string DogType;

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} är en hund, säger: Voff!");
        }
    }

}
