using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer.Demons
{
    internal class Demon : LivingItem
    {
        public Demon(int x, int y) : base(x, y) 
        {
            State = DemonStateType.Idle;
        }

        public enum DemonStateType { Idle, Move, Attack }
        public DemonStateType State { get; set; }
        public int Health { get => health; set => health = value; }
        public int CombatPoints { get; protected set; }
        public bool Damaged { get; set; }

        public void UpdateState(Player p)
        {
            double distance = (int)Position.Distance(p.Position, this.Position);
            if (distance <= this.SightRange)
            {
                State = DemonStateType.Move;
            }

            if (distance <= this.AttackRange && this.Position.GetDot(p.Position, this.Direction) > 0)
            {
                State = DemonStateType.Attack;
            }
            
            if (distance > this.SightRange)
            {
                State = DemonStateType.Idle;
            }
        }

        public void TakeDamage(int dmg)
        {
            Health -= dmg;
            if (Health <= 0)
            {
                Alive = false;
            }
        }
    }
}
