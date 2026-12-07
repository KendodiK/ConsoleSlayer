using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer.Items
{
    internal class Door : Item
    {
        bool Opened { get; set; } = false;
        bool rotated  = false;

        public bool Rotated
        {
            get { return this.rotated; }
            set 
            {
                if (value == true) this.ConsoleSprite = new ConsoleSprite("./imgs/door_closed_r.png");
                this.rotated = value; 
            }
        }
        public Door(int x, int y) : base(x, y)
        {
            SetInitialProperties();
        }

        private void SetInitialProperties()
        {
            ConsoleSprite = new ConsoleSprite("./imgs/door_closed.png");
        }

        public void Interact()
        {
            if (!Opened)
            {
                Opened = true;
                if (rotated) ConsoleSprite = new ConsoleSprite("./imgs/door_open_r.png");
                else ConsoleSprite = new ConsoleSprite("./imgs/door_open.png");
                Hollow = true;
            }
        }
    }
}
