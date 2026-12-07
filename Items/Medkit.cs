using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer.Items
{
    internal class Medkit : Item
    {
        public Medkit(int x, int y) : base(x, y)
        {
            SetInitialProperties();
        }

        public bool Available { get; set; } //could be moved to a new ConsumableItem parent class

        private void SetInitialProperties()
        {
            Available = true;
            ConsoleSprite = new ConsoleSprite("./imgs/medkit.png");
        }

        public void Interact()
        {
            if (Available)
            {
                Available = false;
                Hollow = true;
            }
        }
    }
}
