using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace ConsoleSlayer
{
    internal class LivingItem : Item
    {
        public LivingItem(int x, int y) : base(x, y)
        {
            Alive = true;
        }

        public bool Alive { get; set; }
        public int  SightRange { get; set; }
        public int AttackRange { get; set; }
        public int Direction { get; set; }
        public Position OldPosition { get; set; }
        public ConsoleSprite DamageSpite { get; set; }
        public int[] Damage { get; set; }

        protected int health;
        public new Position Position
        {
            get => base.Position;
            set
            {
                OldPosition = base.Position;
                base.Position = value;
            }
        }

        public void ChangeDirection(int newDirection)
        {
            OldPosition = Position;
            if (Direction == 0)
            {
                switch (newDirection)
                {
                    case 90:
                        RotateSprites(90);
                        Direction = newDirection;
                        break;
                    case 180:
                        RotateSprites(180);
                        Direction = newDirection;
                        break;
                    case 270:
                        RotateSprites(270);
                        Direction = newDirection;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("Direction must be a multiple of 90 degrees.");
                }
            }
            else if (Direction == 90)
            {
                switch (newDirection)
                {
                    case 0:
                        RotateSprites(270);
                        Direction = newDirection;
                        break;
                    case 180:
                        RotateSprites(90);
                        Direction = newDirection;
                        break;
                    case 270:
                        RotateSprites(180);
                        Direction = newDirection;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("Direction must be a multiple of 90 degrees.");
                }
            }
            else if (Direction == 180)
            {
                switch (newDirection)
                {
                    case 0:
                        RotateSprites(180);
                        Direction = newDirection;
                        break;
                    case 90:
                        RotateSprites(270);
                        Direction = newDirection;
                        break;
                    case 270:
                        RotateSprites(90);
                        Direction = newDirection;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("Direction must be a multiple of 90 degrees.");
                }
            }
            else if (Direction == 270)
            {
                switch (newDirection)
                {
                    case 0:
                        RotateSprites(90);
                        Direction = newDirection;
                        break;
                    case 90:
                        RotateSprites(180);
                        Direction = newDirection;
                        break;
                    case 180:
                        RotateSprites(270);
                        Direction = newDirection;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("Direction must be a multiple of 90 degrees.");
                }
            }
            else
            {
                Direction = newDirection;
            }
        }

        private void RotateSprites( int newDirection)
        {
            switch (newDirection)
            {
                case 0:
                    return;
                case 90:
                    ConsoleSprite.Glyph.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    DamageSpite.Glyph.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    break;
                case 180:
                    ConsoleSprite.Glyph.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    DamageSpite.Glyph.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    break;
                case 270:
                    ConsoleSprite.Glyph.RotateFlip(RotateFlipType.Rotate270FlipNone);
                    DamageSpite.Glyph.RotateFlip(RotateFlipType.Rotate270FlipNone);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Direction must be a multiple of 90 degrees.");
            }
        }
    }
}
