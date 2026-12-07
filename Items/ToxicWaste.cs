using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer.Items
{
    internal class ToxicWaste : Item
    {
        public ToxicWaste(int x, int y) : base(x, y)
        {
            SetInitialProperties();
            Hollow = true;
        }

        private void SetInitialProperties()
        {
            ConsoleSprite = new ConsoleSprite("./imgs/toxic_waste.png");
        }
    }
}
