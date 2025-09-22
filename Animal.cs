using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML_Animal
{
    public abstract class Animal
    {
        public string Name;
        public int Age;

        // Abstrakt metod som måste implementeras i subklasser
        public abstract void MakeSound();
    }

}
