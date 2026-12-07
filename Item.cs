using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer
{
    internal class Item
    {
        public ConsoleSprite ConsoleSprite { get; protected set; }
        public Position Position { get; set; }
        public bool Hollow { get; set; }

        public Item(int x, int y)
        {
            Position = new Position(x, y);
            Hollow = false;
        }

        public bool IsPositionOwerlap(Position p)
        {
            if (p.X == Position.X && p.Y == Position.Y) return true;
            return false;
        }
    }
}
