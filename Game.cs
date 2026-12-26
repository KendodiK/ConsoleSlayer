using WMPLib;
using ConsoleSlayer.Demons;
using ConsoleSlayer.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleSlayer
{
    enum SoundEffectType { BFG, Door, ItemPickup, Pain, PlayerDeath, Shotgun, LevelComplete }

    internal class Game
    {
        static public Map map;

        public Game ()
        {
            Player = new Player(0, 0);
            EnemyAutomatics = new Task(UpdateDemons);
            MusicPlayer = new WindowsMediaPlayer();
            SfxPlayer = new WindowsMediaPlayer();
        }

        private Random rnd = new Random();
        public Player Player { get; }
        public bool Exited { get; set; }

        private ConsoleRenderer cr = new ConsoleRenderer("./maps/first.csv");

        private Task EnemyAutomatics { get; set; }
        private Form mainForm;
        private WindowsMediaPlayer MusicPlayer;
        private WindowsMediaPlayer SfxPlayer;

        public void Run(Form form)
        {
            Cursor.Hide();
            mainForm = form;
            PlayMusic("./sounds/Zambolino_Roar.mp3");
            if (Player.Alive)
            {
                cr.RenderMapStrucure(mainForm);
                cr.RenderGame(Player, Player.Ammo, Player.Health);
                EnemyAutomatics.Start();
            }
            else
            {
                MusicPlayer.controls.stop();
                if (!mainForm.IsDisposed && mainForm.IsHandleCreated)
                {
                    mainForm.BeginInvoke((Action)mainForm.Close);
                }
            }
        }

        public void HandleKey(Keys key)
        {
            switch (key)
            {
                case Keys.Escape:
                    KillDemonMoveLogic();
                    MusicPlayer.controls.stop();
                    Exited = true;
                    break;
                case Keys.Up:
                    Position newPos = MovementHandeler(0, Player);
                    if(Player.Position != newPos)
                    {
                        Player.Position = newPos;
                        PassiveInteracting();
                    }
                    break;
                case Keys.Left:
                    newPos = MovementHandeler(270, Player);
                    if (Player.Position != newPos)
                    {
                        Player.Position = newPos;
                        PassiveInteracting();
                    }
                    break;
                case Keys.Down:
                    newPos = MovementHandeler(180, Player);
                    if (Player.Position != newPos)
                    {
                        Player.Position = newPos;
                        PassiveInteracting();
                    }
                    break;
                case Keys.Right:
                    newPos = MovementHandeler(90, Player);
                    if (Player.Position != newPos)
                    {
                        Player.Position = newPos;
                        PassiveInteracting();
                    }
                    break;
                case Keys.D:
                    if (Player.Direction == 0)
                    {
                        ActiveInteracting(0, -1);
                    }
                    else if (Player.Direction == 90)
                    {
                        ActiveInteracting(1, 0);
                    }
                    else if (Player.Direction == 180)
                    {
                        ActiveInteracting(0, 1);
                    }
                    else if (Player.Direction == 270)
                    {
                        ActiveInteracting(-1, 0);
                    }
                    break;
                case Keys.A:
                    PlaySoundEffect(SoundEffectType.Shotgun);
                    PlayerAttackLogic();
                    break;
            }

            if (!Exited)
            {
                cr.RenderGame(Player, Player.Ammo, Player.Health);
            }
        }

        private Position MovementHandeler(int direction, LivingItem livingItem)
        {
            Position p = livingItem.Position;
            switch (direction)
            {
                case 0:
                    if (livingItem.Direction == 0)
                    {
                        Position newPos = new Position(livingItem.Position.X, livingItem.Position.Y - 1);
                        if (cr.IsPositionEmpty(newPos))
                        {
                            p = newPos;
                        }
                    }
                    else
                    {
                        livingItem.ChangeDirection(0);
                    }
                    break;
                case 270:
                    if (livingItem.Direction == 270)
                    {
                        Position newPos = new Position(livingItem.Position.X - 1, livingItem.Position.Y);
                        if (cr.IsPositionEmpty(newPos))
                        {
                            p = newPos;
                        }
                    }
                    else
                    {
                        livingItem.ChangeDirection(270);
                    }
                    break;
                case 180:
                    if (livingItem.Direction == 180)
                    {
                        Position newPos = new Position(livingItem.Position.X, livingItem.Position.Y + 1);
                        if (cr.IsPositionEmpty(newPos))
                        {
                            p = newPos;
                        }
                    }
                    else
                    {
                        if (livingItem is Demon)
                        {
                            Console.WriteLine();
                        }
                        livingItem.ChangeDirection(180);
                    }
                    break;
                case 90:
                    if (livingItem.Direction == 90)
                    {
                        Position newPos = new Position(livingItem.Position.X + 1, livingItem.Position.Y);
                        if (cr.IsPositionEmpty(newPos))
                        {
                            p = newPos;
                        }
                    }
                    else
                    {
                        livingItem.ChangeDirection(90);
                    }
                    break;
            }
            return p;
        }

        private void ActiveInteracting(int x, int y)
        {
            int MedIndex = map.Medkits.FindIndex(m => m.Position.X == Player.Position.X + x && m.Position.Y == Player.Position.Y + y);
            int AmmoIndex = map.Ammos.FindIndex(a => a.Position.X == Player.Position.X + x && a.Position.Y == Player.Position.Y + y);
            int DoorIndex = map.Doors.FindIndex(d => d.Position.X == Player.Position.X + x && d.Position.Y == Player.Position.Y + y);
            if (MedIndex != -1)
            {
                PlaySoundEffect(SoundEffectType.ItemPickup);
                Medkit mk = map.Medkits[MedIndex];
                cr.RenderSingleSpite(mk.Position, ConsoleRenderer.floorSprite);
                mk.Interact();
                Player.PickUpHealth(25);
                map.Medkits.Remove(mk);
            }
            else if (AmmoIndex != -1)
            {
                PlaySoundEffect(SoundEffectType.ItemPickup);
                Ammo am = map.Ammos[AmmoIndex];
                cr.RenderSingleSpite(am.Position, ConsoleRenderer.floorSprite);
                am.Interact();
                Player.PickUpAmmo(5);
                map.Ammos.Remove(am);
            }
            else if (DoorIndex != -1)
            {
                PlaySoundEffect(SoundEffectType.Door);
                Door door = map.Doors[DoorIndex];
                door.Interact();
                cr.RenderSingleSpite(door.Position, door.ConsoleSprite);
            }
        }

        private void PassiveInteracting()
        {
            int lvexIndex = map.Exits.FindIndex(l => l.IsPositionOwerlap(Player.Position));
            int toxWastIndex = map.ToxicWastes.FindIndex(t => t.IsPositionOwerlap(Player.Position));
            if (lvexIndex != -1)
            {
                //new Map?
                KillDemonMoveLogic();
                //^not needed, when there is other map;
                PlaySoundEffect(SoundEffectType.LevelComplete);
                if (!mainForm.IsDisposed && mainForm.IsHandleCreated)
                {
                    mainForm.BeginInvoke((Action)mainForm.Close);
                }
            }
            else if (toxWastIndex != -1)
            {
                PlaySoundEffect(SoundEffectType.Pain);
                Player.TakeDamage(5);
            }
        }

        private void KillDemonMoveLogic()
        {
            Player.Alive = false;
            EnemyAutomatics.Wait();
            EnemyAutomatics.Dispose();
        }

        private void UpdateDemons()
        {
            while (Player.Alive)
            {
                foreach (Demon d in map.Demons)
                {
                    if (!Player.Alive)
                        break;

                    if (!d.Alive)
                        continue;

                    d.UpdateState(Player);

                    switch (d.State)
                    {
                        case Demon.DemonStateType.Move:
                            DemonMoveLogic(d);
                            break;
                        case Demon.DemonStateType.Attack:
                            if (!CheckForWalls(d.Position, Player.Position))
                            {
                                DemonAttackLogic(d);
                            }
                            break;
                    }
                }

                if (Player.Alive)
                    Thread.Sleep(500);
            }

            // The method returns; the task then completes naturally.
            if (mainForm != null && !mainForm.IsDisposed && mainForm.IsHandleCreated)
                mainForm.BeginInvoke((Action)mainForm.Close);
        }

        private void CleanUpDemons()
        {
            List<Demon> clean = new List<Demon>();
            foreach(Demon d in map.Demons)
            {
                if (d.Alive)
                {
                    clean.Add(d);
                }
                else
                {
                    cr.RenderSingleSpite(d.Position, ConsoleRenderer.floorSprite);
                }
            }
            map.Demons = clean;
        }

        private void DemonMoveLogic(Demon d)
        {
            int dir = Position.Direction(d.Position, Player.Position);

            Position newPos = MovementHandeler(dir, d);
            if (d.Position != newPos)
            { 
                d.Position = newPos;
            }
            mainForm.BeginInvoke((Action)(() =>  //it runs and renders permanently, even when not needed
            {
                if (d.Damaged)
                {
                    cr.RenderGame(d, tookDamage: true);
                }
                else
                {
                    cr.RenderGame(d);
                }
            }));
            if (d.Damaged) d.Damaged = false;
        }

        private void DemonAttackLogic(Demon d)
        {
            int damage = CalculateDamage(d, Position.Distance(d.Position, Player.Position));
            PlaySoundEffect(SoundEffectType.Pain);
            Player.TakeDamage(damage);
            mainForm.BeginInvoke((Action)(() =>
            {
                cr.RenderGame(Player, Player.Ammo, Player.Health, tookDamage: true); //bug: player turns [0, -1]
            }));
        }

        private List<int> GetDemonIdsWithinDistance()
        {
            List<int> idsWithinDistance = new List<int>();
            for (int i = 0; i < map.Demons.Count(); i++)
            {
                if ((int)Position.Distance(map.Demons[i].Position, Player.Position) <= Player.AttackRange 
                    && Player.Position.GetDot(map.Demons[i].Position, Player.Direction) > 0)
                {
                    idsWithinDistance.Add(i);
                }
            }
            return idsWithinDistance;
        }

        public void PlayerAttackLogic()
        {
            if (Player.Ammo > -1)
            {
                Player.Shoot();
                List<int> idsWithinDistance = GetDemonIdsWithinDistance();
                if (idsWithinDistance.Count() > 0)
                {
                    foreach (int id in idsWithinDistance)
                    {
                        if (id < map.Demons.Count && map.Demons[id] != null)
                        {
                            if (!CheckForWalls(Player.Position, map.Demons[id].Position))
                            {
                                int damage = CalculateDamage(Player, Position.Distance(map.Demons[id].Position, Player.Position));

                                map.Demons[id].TakeDamage(damage);
                                map.Demons[id].Damaged = true;

                                if (!map.Demons[id].Alive)
                                {
                                    Player.AddCombatPoints(map.Demons[id].CombatPoints);
                                    CleanUpDemons();
                                }
                            }
                        }
                    }
                }
            }
        }

        private int CalculateDamage(LivingItem li, double distance)
        {
            return (int)((int)(2 * rnd.Next(li.Damage[0], li.Damage[1])) / (1 + distance * 0.1));
        }

        public void PlaySoundEffect(SoundEffectType soundEffect)
        {
            switch (soundEffect)
            {
                case SoundEffectType.BFG:
                    MusicPlayer.URL = "./sounds/bfg.wav";
                    break;
                case SoundEffectType.Door:
                    SfxPlayer.URL = "./sounds/door.wav";
                    break;
                case SoundEffectType.ItemPickup:
                    SfxPlayer.URL = "./sounds/item_pickup.wav";
                    SfxPlayer.controls.play();
                    break;
                case SoundEffectType.Pain:
                    SfxPlayer.URL = "./sounds/pain.wav";
                    break;
                case SoundEffectType.PlayerDeath:
                    MusicPlayer.controls.stop();
                    MusicPlayer.URL = "./sounds/player_death.wav";
                    break;
                case SoundEffectType.Shotgun:
                    SfxPlayer.URL = "./sounds/shotgun.mp3";
                    break;
                case SoundEffectType.LevelComplete:
                    MusicPlayer.controls.stop();
                    MusicPlayer.URL = "./sounds/level_complete.wav";
                    break;
            }
            SfxPlayer.controls.play();
        }

        public void PlayMusic(string musicFilePath)
        {
            MusicPlayer.URL = musicFilePath;
            MusicPlayer.settings.setMode("loop", true);
            MusicPlayer.controls.play();
        }
    
        private bool CheckForWalls(Position from, Position to)
        {
            // Digital Differential Analyzer (DDA) algorithm for line rasterization
            int x0 = from.X;
            int y0 = from.Y;
            int x1 = to.X;
            int y1 = to.Y;

            // Calculate differences
            int dx = x1 - x0;
            int dy = y1 - y0;

            // Determine number of steps
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));

            if (steps == 0)
            {
                return false; // Same position, no wall check needed
            }

            // Calculate increments
            float xIncrement = dx / (float)steps;
            float yIncrement = dy / (float)steps;

            // Start from the beginning position
            float x = x0;
            float y = y0;

            // Check each point along the line
            for (int i = 0; i <= steps; i++)
            {
                int currentX = (int)Math.Round(x);
                int currentY = (int)Math.Round(y);

                // Bounds check
                if (currentX < 0 || currentY < 0 || currentX >= 20 || currentY >= 20)
                {
                    return true; // Out of bounds treated as wall
                }

                // Check if this position has a wall
                if (cr.GetPictureBoxAtPosition(currentX, currentY)?.Name == "wall")
                {
                    return true; // Wall found in path
                }

                // Move to next point
                x += xIncrement;
                y += yIncrement;
            }

            return false; // No walls found in the path
        }
    }
}
