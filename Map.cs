using ConsoleSlayer.Demons;
using ConsoleSlayer.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer
{
    internal class Map
    {
        public Map()
        {
            Medkits = new List<Medkit>();
            Ammos = new List<Ammo>();
            BFGCells = new List<BFGCell>();
            Demons = new List<Demon>();
            Doors = new List<Door>();
            ToxicWastes = new List<ToxicWaste>();
            Exits = new List<LevelExit>();
        }

        public List<Medkit> Medkits { get; set; }
        public List<Ammo> Ammos { get; set; }
        public List<BFGCell> BFGCells { get; set; }
        public List<Demon> Demons {  get; set; }
        public List<Door> Doors { get; set; }
        public List<ToxicWaste> ToxicWastes { get; set; }
        public List<LevelExit> Exits { get; set; }
        public Position HealthDisp { get; set; }
        public Position AmmoDisp { get; set; }

        public bool IsSpaceEmpty(Position position)
        {
            if (Medkits.Any(m => m.Position.X == position.X && m.Position.Y == position.Y && m.Hollow)) return true;
            if (Ammos.Any(a => a.Position.X == position.X && a.Position.Y == position.Y && a.Hollow)) return true;
            if (BFGCells.Any(b => b.Position.X == position.X && b.Position.Y == position.Y && b.Hollow)) return true;
            if (Doors.Any(d => d.Position.X == position.X && d.Position.Y == position.Y && d.Hollow)) return true;
            if (ToxicWastes.Any(t => t.Position.X == position.X && t.Position.Y == position.Y && t.Hollow)) return true;
            if (Exits.Any(e => e.Position.X == position.X && e.Position.Y == position.Y && e.Hollow)) return true;
            return false;
        }
    }
}
