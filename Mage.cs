using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_10_kuzmina_C
{
    public class Mage : IUnit
    {
        public string Name { get; private set; }
        public int Health { get; private set; }

        public Mage(string name)
        {
            Name = name;
            Health = 100;
        }
        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} бьет магией {target.Name}");
        }
    }
}
