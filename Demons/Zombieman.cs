using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer.Demons
{
    internal class Zombieman : Demon
    {
        public Zombieman(int x, int y) : base(x, y)
        {
            Direction = 0;
            ConsoleSprite = new ConsoleSprite("./imgs/dg.png");
            DamageSpite = new ConsoleSprite("./imgs/dg_dmg.png");
            Health = 20;
            SightRange = 3;
            AttackRange = 1;
            CombatPoints = 1;
            Damage = new int[2] { 3, 15 };
        }
    }
}
