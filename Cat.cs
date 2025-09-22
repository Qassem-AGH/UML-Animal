using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML_Animal
{
    public class Cat : Animal
    {
        public string CatColor;

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} är en katt, säger: Mjau!");
        }
    }

}
