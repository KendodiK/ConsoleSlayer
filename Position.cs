using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ConsoleSlayer
{
    internal class Position
    {
        public Position(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        private int x, y;
        private int[] faceDir = { 0, -1 };

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }

        public static Position Add (Position p_1,  Position p_2)
        {
            int x = p_1.x + p_2.x;
            int y = p_1.y + p_2.y;
            Position newPos = new Position(x, y);

            return newPos;
        }

        private static int[] GetDirectionVector(int direction)
        {
            int[] dirVector = { 0, 0 };
            switch (direction)
            {
                case 0:
                    dirVector[1] = -1;
                    break;
                case 90:
                    dirVector[0] = 1;
                    break;
                case 180:
                    dirVector[1] = 1;
                    break;
                case 270:
                    dirVector[0] = -1;
                    break;
            }
            return dirVector;
        }

        ///<summary>
        ///Returns the dot product of two vectors, represented as integer arrays. You can get if the vectors are pointing in the same direction, so for example, if the player is facing the enemy or not.
        ///</summary>
        public int GetDot(Position aimPoz, int direction = -1 )
        {
            int[] toPlayer = { aimPoz.x - x, aimPoz.y - y };
            if (direction != -1)
            {
                faceDir = GetDirectionVector(direction);
            }
            return faceDir[0] * toPlayer[0] + faceDir[1] * toPlayer[1];
        }

        ///<summary>
        ///Returns the cross product of two vectors, represented as integer arrays. You can get the orientation of the vectors, so for example, if the player is to the left or right of the enemy.
        ///</summary>
        public int GetCross(Position aimPoz, int direction = -1)
        {
            int[] toPlayer = { aimPoz.x - x, aimPoz.y - y };
            if (direction != -1)
            {
                faceDir = GetDirectionVector(direction);
            } 
            return faceDir[0] * toPlayer[1] - faceDir[1] * toPlayer[0];
        }

        public static double Distance (Position p_1, Position p_2)
        {
            return Math.Sqrt(Math.Pow((p_2.X - p_1.X), 2) + Math.Pow((p_2.Y - p_1.Y), 2));
        }

        public static int Direction(Position selfPos, Position aimPoz) 
        {
            int cross = selfPos.GetCross(aimPoz);
            int dot = selfPos.GetDot(aimPoz);

            if (dot > 0)
            {
                return 0;
            }
            else if (dot < 0)
            {
                return 180;
            }
            if (cross < 0)
            {
                return 270;
            }
            else if (cross > 0)
            {
                return 90;
            }
            return -1;
        }

    }
}
