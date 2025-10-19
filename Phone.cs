using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba10_Kuzmina_C
{
    public class Phone : ISound
    {
        public void MakeSound()
        {
            Console.WriteLine("Дзынь-дзынь!");
        }
    }
}
