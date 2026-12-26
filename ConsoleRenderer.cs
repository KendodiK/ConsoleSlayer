using ConsoleSlayer.Demons;
using ConsoleSlayer.Items;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace ConsoleSlayer
{
    internal class ConsoleRenderer
    {
        static public ConsoleSprite floorSprite = new ConsoleSprite("./imgs/floor.png");

        public ConsoleRenderer(string filePath)
        {
            this.filePath = filePath;
        }

        private PictureBox[,] pictureBoxes = new PictureBox[20, 20];
        private Label healthDisp, ammoDisp;
        private readonly Dictionary<LivingItem, System.Windows.Forms.Timer> damageTimers = new Dictionary<LivingItem, System.Windows.Forms.Timer>();
        private int health, ammo;
        private readonly string filePath;


        public void RenderSingleSpite(Position p, ConsoleSprite cs, string name = "")
        {
            if (name != "") pictureBoxes[p.X, p.Y].Name = name;
            if (pictureBoxes[p.X, p.Y] == null) return;

            pictureBoxes[p.X, p.Y].Image = cs.Glyph;
        }

        public PictureBox GetPictureBoxAtPosition(int x, int y)
        {
            if (x < 0 || y < 0 || x >= pictureBoxes.GetLength(0) || y >= pictureBoxes.GetLength(1))
            {
                return null;
            }
            return pictureBoxes[x, y];
        }

        public void RenderGame(LivingItem l, int a = 0, int h = 0, bool tookDamage = false)
        {
            tookDamage = h > 0 && health > h;
            health = h > 0 ? h : this.health;
            ammo = a > 0 ? a : this.ammo;

            if (l.OldPosition != null && l.OldPosition != l.Position)
            {
                if (l is Player)
                {
                    RenderPlayerMove((Player)l);
                }
                else //duplicated lines, should be optimized
                {
                    if (Game.map.ToxicWastes.Any(t => t.Position.X == l.OldPosition.X && t.Position.Y == l.OldPosition.Y))
                    {
                        RenderSingleSpite(l.OldPosition, Game.map.ToxicWastes[0].ConsoleSprite); //could be changed to exact one, but not nessessary
                    }
                    else
                    {
                        RenderSingleSpite(l.OldPosition, floorSprite);
                    }
                }
            }
            ammoDisp.Text = Convert.ToString(ammo);
            healthDisp.Text = Convert.ToString(health);
            RenderSingleSpite(l.Position, damageTimers.ContainsKey(l) ? l.DamageSpite : l.ConsoleSprite);
            if (tookDamage)
            {
                ShowDamageMarker(l);
            }
        }

        private void RenderPlayerMove(Player p)
        {
            int doorIndex = Game.map.Doors.FindIndex(d => d.Position.X == p.OldPosition.X && d.Position.Y == p.OldPosition.Y);
            if (Game.map.ToxicWastes.Any(t => t.Position.X == p.OldPosition.X && t.Position.Y == p.OldPosition.Y))
            {
                RenderSingleSpite(p.OldPosition, Game.map.ToxicWastes[0].ConsoleSprite); //could be changed to exact one, but not nessessary
            }
            else if (doorIndex != -1)
            {
                RenderSingleSpite(p.OldPosition, Game.map.Doors[doorIndex].ConsoleSprite);
            }
            else if (Game.map.Exits.Any(e => e.Position.X == p.OldPosition.X && e.Position.Y == p.OldPosition.Y))
            {
                RenderSingleSpite(p.OldPosition, Game.map.Exits[0].ConsoleSprite); //could be changed to exact one, but not nessessary
            }
            else
            {
                RenderSingleSpite(p.OldPosition, floorSprite);
            }
            
        }

        public bool IsPositionEmpty(Position p)
        {
            if (p.X < 0 || p.Y < 0 || p.X >= pictureBoxes.GetLength(0) || p.Y >= pictureBoxes.GetLength(1)) return false;
            if (pictureBoxes[p.X, p.Y] == null) return false;
            if (Game.map.IsSpaceEmpty(p)) return true;
            if (pictureBoxes[p.X, p.Y].Image == floorSprite.Glyph) return true;
            return false;
        }


        public void RenderMapStrucure(Form form)
        {
            int sideWH = 50;
            for (int i = 0; i < pictureBoxes.GetLength(0); i++)
            {
                for (int j = 0; j < pictureBoxes.GetLength(1); j++)
                {
                    PictureBox pb = new PictureBox();
                    pb.Image = floorSprite.Glyph;
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Height = sideWH;
                    pb.Width = sideWH;
                    pb.Left = i * sideWH;
                    pb.Top = j * sideWH;

                    pictureBoxes[i, j] = pb;
                    form.Controls.Add(pb);
                }
            }

            Game.map = MapBuilder(filePath, sideWH);
        }

        private Map MapBuilder(string filePath, int sideWH)
        {
            Map map = new Map();
            StreamReader sr = new StreamReader(filePath);
            int lineCount = 0;                              //multiple things in single tile could been implemented
            while (!sr.EndOfStream)
            {
                string[] line = sr.ReadLine().Split(';');
                for (int i = 0; i < line.Length; i++)
                {
                    switch (line[i])
                    {
                        case "w":
                            Wall wall = new Wall(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), wall.ConsoleSprite, "wall");
                            break;
                        case "Ap":
                            Position newPos = new Position(i, lineCount);
                            map.AmmoDisp = newPos;
                            ammoDisp = new Label 
                            {
                                Width = sideWH,
                                Height = sideWH,
                                BackColor = Color.Transparent,
                                TextAlign = ContentAlignment.MiddleCenter,
                                Font = new Font("Arial", 12, FontStyle.Bold),
                            };
                            pictureBoxes[i, lineCount].Controls.Add(ammoDisp);
                            RenderSingleSpite(newPos, new ConsoleSprite("./imgs/ammo_p.png"), "wall");
                            break;
                        case "Hp":
                            Position healthPos = new Position(i, lineCount);
                            map.HealthDisp = healthPos;
                            healthDisp = new Label
                            {
                                Width = sideWH,
                                Height = sideWH,
                                BackColor = Color.Transparent,
                                TextAlign = ContentAlignment.MiddleCenter,
                                Font = new Font("Arial", 12, FontStyle.Bold),
                            };
                            pictureBoxes[i, lineCount].Controls.Add(healthDisp);
                            RenderSingleSpite(healthPos, new ConsoleSprite("./imgs/health_p.png"), "wall");
                            break;
                        case "M":
                            Medkit medkit = new Medkit(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), medkit.ConsoleSprite);
                            map.Medkits.Add(medkit);
                            break;
                        case "A":
                            Ammo ammo = new Ammo(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), ammo.ConsoleSprite);
                            map.Ammos.Add(ammo);
                            break;
                        case "B":
                            BFGCell bFGCell = new BFGCell(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), bFGCell.ConsoleSprite); //Enemies could be added here
                            map.BFGCells.Add(bFGCell);
                            break;
                        case "T":
                            ToxicWaste toxicWaste = new ToxicWaste(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), toxicWaste.ConsoleSprite);
                            map.ToxicWastes.Add(toxicWaste);
                            break;
                        case "D":
                            Door door = new Door(i, lineCount);
                            if (pictureBoxes[i, lineCount - 1].Name == "wall")
                            {
                                door.Rotated = true;
                            }
                            RenderSingleSpite(new Position(i, lineCount), door.ConsoleSprite);
                            map.Doors.Add(door);
                            break;
                        case "E":
                            LevelExit exit = new LevelExit(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), exit.ConsoleSprite);
                            map.Exits.Add(exit);
                            break;
                        case "E1":
                            Zombieman zombieman = new Zombieman(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), zombieman.ConsoleSprite);
                            map.Demons.Add(zombieman);
                            break;
                        case "E2":
                            PinkTerror pinkTerror = new PinkTerror(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), pinkTerror.ConsoleSprite);
                            map.Demons.Add(pinkTerror);
                            break;
                        default:
                            RenderSingleSpite(new Position(i, lineCount), floorSprite);
                            break;
                    }
                }
                lineCount++;
            }
            return map;
        }

        private void ShowDamageMarker(LivingItem li)
        {
            RenderSingleSpite(li.Position, li.DamageSpite);
            Thread.Sleep(100);
        }
    }
}
