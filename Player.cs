using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer
{
    internal class Player : LivingItem
    {
        private int ammo;
        private readonly object positionLock = new object();
        public int CombatPoints { get; set; }
        public int MaxHealth { get; set; }
        public int MaxAmmo { get; set; }
        public int Ammo
        {
            get => ammo;
            set
            {
                if (value >= 0 && value <= MaxAmmo)
                {
                    ammo = value;
                }
                if (value < 0)
                {
                    ammo = 0;
                }
                if (value > MaxAmmo)
                {
                    ammo = MaxAmmo;
                }
            }
        }
        public int Health
        {
            get => health;
            set
            {
                if (value >= 0 && value <= MaxHealth)
                {
                    health = value;
                }
                if (value < 0)
                {
                    health = 0;
                }
                if (value > MaxHealth)
                {
                    health = MaxHealth;
                }
            }
        }

        public Player(int x, int y) : base(x, y)
        {
            Direction = 0;
            ConsoleSprite = new ConsoleSprite("./imgs/sm.png");
            DamageSpite = new ConsoleSprite("./imgs/sm_dmg.png");
            SightRange = 8;
            AttackRange = 5;
            Alive = true;
            MaxHealth = (int)(100 + ((double)CombatPoints / 10));
            MaxAmmo = (int)(10 + ((double)CombatPoints / 50));
            Health = 100;
            Ammo = 7;
            Damage = new int[2] { 35, 105};
        }

        public new Position Position
        {
            get
            {
                lock (positionLock)
                {
                    return base.Position;
                }
            }
            set
            {
                lock (positionLock)
                {
                    base.Position = value;
                }
            }
        }

        public void Shoot()
        {
            if (Ammo > 0)
            {
                Ammo--;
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

        public void AddCombatPoints(int points)
        {
            CombatPoints += points;
        }

        public void PickUpAmmo(int ammoPoints)
        {
            if (Ammo < MaxAmmo && Ammo + ammoPoints <= MaxAmmo)
            {
                Ammo += ammoPoints;
            }
            else if (Ammo + ammoPoints > MaxAmmo)
            {
                Ammo = MaxAmmo;
            }
        }

        public void PickUpHealth(int healthPoints)
        {
            if (Health < MaxHealth && Health + healthPoints <= MaxHealth)
            {
                Health += healthPoints;
            }
            else if (Health + healthPoints > MaxHealth)
            {
                Health = MaxHealth;
            }
        }
    }
}
