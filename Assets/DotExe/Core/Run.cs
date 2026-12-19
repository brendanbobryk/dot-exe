using System;

namespace DotExe
{
    public enum Phase { Ready, Running, Paused, Crashed, Finished }
    public enum ActionPose { None, Slash, Throw }

    [Flags]
    public enum Cue { None = 0, Jump = 1, Strike = 2, Hit = 4, Damage = 8, Crash = 16, Finish = 32 }

    public readonly struct Controls
    {
        public readonly bool Turn, Jump, Attack;
        public readonly float AimX, AimY;

        public Controls(bool turn = false, bool jump = false, bool attack = false,
            float aimX = 0, float aimY = 0)
        {
            Turn = turn;
            Jump = jump;
            Attack = attack;
            AimX = aimX;
            AimY = aimY;
        }
    }

    public sealed class Drone
    {
        public readonly float X, Y;
        public float DestroyedAt = -1;
        public bool Alive => DestroyedAt < 0;
        public Drone(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public sealed class Run
    {
        public const int TicksPerSecond = 120;
        public const float Tick = 1f / TicksPerSecond;
        public const int MaxHealth = 3;
        public Phase Phase { get; private set; } = Phase.Ready;
        public Course Level { get; }
        public Runner Player { get; }
        public Drone[] Drones { get; }
        public bool InFoundry => Level == Course.Foundry;
        public float Progress => InFoundry
            ? Player.Y / Level.FinishHeight
            : (Player.X - Course.Start) / (Level.Finish - Course.Start);

        public Run(Course course = null)
        {
            Level = course ?? Course.Relay;
            Player = new Runner(Level);
            Drones = Array.ConvertAll(Level.DroneSpawns, x =>
            {
                var floor = Array.Find(Level.Roofs, roof => roof.ContainsX(x));
                return new Drone(x, floor.Height + 20);
            });
        }

        public int Health { get; private set; } = MaxHealth;
        public int Ticks { get; private set; }
        public float Seconds => Ticks * Tick;
        public bool AimAssist = true;
        public float HitTime { get; private set; } = -1;
        public ActionPose Pose { get; private set; }
        public int AttackDirection { get; private set; }
        public float ShotX { get; private set; }
        public float ShotY { get; private set; }
        public bool ShotActive => shotTime > 0;
        public bool ShotLeft => vx < 0;
        public float CameraHeight { get; private set; }

        private float cooldown, shotTime, vx, vy;
        private int lastFloor;

        public void Start()
        {
            if (Phase == Phase.Ready || Phase == Phase.Paused) Phase = Phase.Running;
        }

        public void Pause()
        {
            if (Phase == Phase.Running) Phase = Phase.Paused;
        }

        public Cue Step(Controls input)
        {
            if (Phase != Phase.Running) return Cue.None;
            Ticks++;
            Cue result = Player.Step(Tick, input.Turn, input.Jump) ? Cue.Jump : Cue.None;
            if (Player.Grounded) lastFloor = (int)Player.Y;
            float target = Math.Max(lastFloor, Player.Y - 24);
            if (Player.OnWall) target = Player.Y;
            else if (InFoundry && Player.Y < lastFloor) target = Player.Y;
            CameraHeight += (target - CameraHeight) * 0.065f;

            cooldown -= Tick;
            if (cooldown < 0.19f) Pose = ActionPose.None;
            if (input.Attack && cooldown <= 0) result |= Attack(input);
            if (ShotActive) result |= Fly();

            foreach (Drone drone in Drones)
            {
                if (!drone.Alive || Seconds - HitTime < 0.85f) continue;
                if (Math.Abs(drone.X - Player.X) > 15 || Math.Abs(drone.Y - Player.Y - 12) > 18) continue;
                Health--;
                HitTime = Seconds;
                result |= Cue.Damage;
            }

            if (Health <= 0 || Player.Y < lastFloor - Course.KillDepth)
            {
                Phase = Phase.Crashed;
                result |= Cue.Crash;
            }
            else if (Player.X >= Level.Finish && Player.Y >= Level.FinishHeight)
            {
                Phase = Phase.Finished;
                result |= Cue.Finish;
            }
            return result;
        }

        // A tap slashes at arm's length or throws forward. Dragging always throws.
        private Cue Attack(Controls input)
        {
            cooldown = 0.36f;
            bool tap = input.AimX == 0 && input.AimY == 0;
            float dx = tap ? Player.Direction : input.AimX;
            float dy = tap ? 0 : input.AimY;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            dx /= length;
            dy /= length;
            AttackDirection = dx == 0 ? Player.Direction : Math.Sign(dx);

            ShotX = Player.X;
            ShotY = Player.Y + 13;
            float nearest = 230;
            Drone lockOn = null;
            foreach (Drone drone in Drones)
            {
                if (!drone.Alive) continue;
                float x = drone.X - ShotX;
                float y = drone.Y - ShotY;
                if (tap && x * Player.Direction >= -6 && x * Player.Direction < 34 && Math.Abs(y) < 22)
                {
                    Pose = ActionPose.Slash;
                    drone.DestroyedAt = Seconds;
                    return Cue.Strike | Cue.Hit;
                }
                float distance = (float)Math.Sqrt(x * x + y * y);
                // Only correct a shot within 20 degrees of the player's chosen aim.
                if (!AimAssist || distance >= nearest || distance < 1 || x * dx + y * dy < distance * 0.94f)
                    continue;
                nearest = distance;
                lockOn = drone;
            }

            if (lockOn != null)
            {
                dx = (lockOn.X - ShotX) / nearest;
                dy = (lockOn.Y - ShotY) / nearest;
            }
            Pose = ActionPose.Throw;
            vx = dx * 720;
            vy = dy * 720;
            shotTime = 0.35f;
            return Cue.Strike;
        }

        private Cue Fly()
        {
            ShotX += vx * Tick;
            ShotY += vy * Tick;
            shotTime -= Tick;
            if (Level.IsSolid(ShotX, ShotY))
            {
                shotTime = 0;
                return Cue.None;
            }
            foreach (Drone drone in Drones)
            {
                if (!drone.Alive || Math.Abs(ShotX - drone.X) > 12 || Math.Abs(ShotY - drone.Y) > 9)
                    continue;
                shotTime = 0;
                drone.DestroyedAt = Seconds;
                return Cue.Hit;
            }
            return Cue.None;
        }
    }
}
