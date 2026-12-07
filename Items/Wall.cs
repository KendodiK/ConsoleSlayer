using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer.Items
{
    internal class Wall : Item
    {
        public Wall(int x, int y) : base(x, y)
        {
            SetInitialProperties();
        }

        private void SetInitialProperties()
        {
            ConsoleSprite = new ConsoleSprite("./imgs/wall.png");
        }
    }
}
