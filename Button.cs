using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba10_Kuzmina_C
{
    public class Button
    {
        public event Action OnSlick;
        public void Click()
        {
            OnSlick?.Invoke();
        }
    }
}
