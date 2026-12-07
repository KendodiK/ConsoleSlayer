using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer.Demons
{
    internal class PinkTerror : Demon
    {
        public PinkTerror(int x, int y) : base(x, y)
        {
            Direction = 0;
            ConsoleSprite = new ConsoleSprite("./imgs/ph.png");
            DamageSpite = new ConsoleSprite("./imgs/ph_dmg.png");
            Health = 20;
            SightRange = 6;
            AttackRange = 3;
            CombatPoints = 3;
            Damage = new int[2] { 3, 24 };

        }
    }
}
