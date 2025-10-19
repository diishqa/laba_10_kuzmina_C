using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_10_kuzmina_C
{
    public class Arena
    {
        private List<IUnit> _units = new();
        public void AddUnit(IUnit unit)
        {
            _units.Add(unit);
        }
        public void StastBattle()
        {
            Console.WriteLine("Битва началась");
            foreach(var attacker in _units)
            {
                foreach(var defender in _units)
                {
                    if (attacker != defender)
                        attacker.Attack(defender);
                }
            }
        }

    }
}
