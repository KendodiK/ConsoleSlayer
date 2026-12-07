using ConsoleSlayer.Items;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleSlayer
{
    /*internal class MapRenderer : ConsoleRenderer //!!Class not in use!!
    {

        public Map MapBuilder(string filePath)
        {
            Map map = new Map();
            StreamReader sr = new StreamReader(filePath);
            int lineCount = 0;                              //multiple things in single tile could been implemented
            while (!sr.EndOfStream)
            {
                string[] line = sr.ReadLine().Split(';');
                for (int i = 0; i < line.Length; i++)
                {
                    switch(line[i])
                    {
                        case "w":
                            Wall wall = new Wall(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), wall.ConsoleSprite);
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
                            break;
                        case "D":
                            Door door = new Door(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), door.ConsoleSprite);
                            map.Doors.Add(door);
                            break;
                        case "E":
                            LevelExit exit = new LevelExit(i, lineCount);
                            RenderSingleSpite(new Position(i, lineCount), exit.ConsoleSprite);
                            map.Exits.Add(exit);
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
}*/
}
