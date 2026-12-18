using System;

namespace DotExe
{
    public sealed class Runner
    {
        public const float Speed = 144f;
        public const float ClimbSpeed = 104f;
        public const float StickWindow = 0.14f;
        public const float Height = 24f;
        public const float Radius = 6f;
        private const float JumpSpeed = 288f;
        private const float Gravity = 734f;
        private const float CoyoteTime = 0.075f;
        private const float JumpBuffer = 0.10f;
        private const float HopLength = 15f;
        private const float HopHeight = 10f;

        public float X { get; private set; } = Course.Start;
        public float Y { get; private set; }
        public float VelocityY { get; private set; }
        public int Direction { get; private set; } = 1;
        public float Stamina { get; private set; } = 1f;
        public bool Resting { get; private set; }
        public bool Grounded { get; private set; } = true;
        public bool OnWall => wall >= 0;
        public bool Sticking => OnWall && stickLeft > 0;
        public float StickTime => stickLeft;
        public bool ApproachingWall => HopProgress > 0;
        public float HopProgress { get; private set; }
        public float ClimbDistance { get; private set; }
        public float WallRemaining => OnWall ? course.Roofs[wall].Height - Y : 0;
        public float KickTime { get; private set; }
        public float RunDistance { get; private set; }

        private readonly Course course;
        private int wall = -1;
        private bool exhausted;
        private float grace, jumpLeft, stickLeft, hopFloor, lastGround;

        public Runner(Course course) => this.course = course;

        // Returns true once for each manual takeoff, including buffered jumps.
        public bool Step(float dt, bool turn, bool jump)
        {
            KickTime = Math.Max(0, KickTime - dt);
            if (jump) jumpLeft = JumpBuffer;
            // Two thumbs can land on the same tick. A wall jump already turns us.
            if (turn && !(OnWall && jumpLeft > 0))
            {
                Direction *= -1;
                wall = -1;
                if (ApproachingWall)
                {
                    HopProgress = 0;
                    grace = CoyoteTime;
                }
            }
            bool tookOff = jumpLeft > 0 && (Grounded || grace > 0 || OnWall || ApproachingWall);
            if (tookOff)
            {
                if (OnWall)
                {
                    Direction *= -1;
                    KickTime = 0.12f;
                }
                VelocityY = JumpSpeed;
                Grounded = false;
                wall = -1;
                grace = jumpLeft = HopProgress = 0f;
            }
            jumpLeft -= dt;
            grace -= dt;

            if (!OnWall) MoveAcross(dt);
            if (OnWall) MoveOnWall(dt);
            else if (!ApproachingWall) MoveVertical(dt);
            return tookOff;
        }

        private void MoveAcross(float dt)
        {
            Resting = false;
            float target = Math.Max(0, X + Speed * Direction * dt);
            for (int index = 0; index < course.Roofs.Length; index++)
            {
                Roof roof = course.Roofs[index];
                if (Y >= roof.Height || Y + Height <= roof.Bottom) continue;
                float edge = Direction > 0 ? roof.Left - Radius : roof.Right + Radius;
                float distance = (edge - target) * Direction;
                if ((X - edge) * Direction > 0 || distance >= HopLength) continue;

                if (distance > 0)
                {
                    // Enter only at the start of the approach. Turning back near a wall
                    // shouldn't teleport the player halfway through an automatic hop.
                    if (ApproachingWall || (Grounded && !exhausted && roof.Height - Y >= 20 &&
                        distance >= HopLength - Speed * dt && course.IsSolid(edge, Y - 1)))
                    {
                        // Lift into the first foot plant. A manual jump remains available
                        // through the whole approach and still gets the airborne wall hold.
                        if (!ApproachingWall) hopFloor = Y;
                        HopProgress = 1 - distance / HopLength;
                        Y = hopFloor + HopHeight * HopProgress * (1.4f - .4f * HopProgress);
                        X = target;
                        Grounded = false;
                        return;
                    }
                    continue;
                }

                bool fromFloor = Grounded || ApproachingWall;
                X = edge;
                if (ApproachingWall) Y = hopFloor + HopHeight;
                HopProgress = 0;
                // Don't convert a missed jump below an open ledge into a free climb.
                if (!fromFloor && VelocityY < 0 && grace <= 0 &&
                    Y + Height / 2 < Math.Min(lastGround, roof.Height)) return;

                // An exhausted runner must recover before automatically climbing again.
                // Without this, landing at the base triggers repeated one-pixel climbs.
                if (exhausted || Stamina <= 0)
                {
                    Resting = Grounded;
                    return;
                }

                wall = index;
                stickLeft = fromFloor ? 0f : StickWindow;
                Grounded = false;
                ClimbDistance = grace = VelocityY = KickTime = 0;
                return;
            }
            if (Grounded) RunDistance += Math.Abs(target - X);
            X = target;
        }

        private void MoveOnWall(float dt)
        {
            if (stickLeft > 0f)
            {
                stickLeft -= dt;
                return;
            }
            if (Stamina <= 0)
            {
                VelocityY = 0;
                exhausted = true;
                wall = -1;
                return;
            }

            VelocityY = ClimbSpeed;
            Stamina = Math.Max(0, Stamina - dt * 1.15f);
            float rise = Math.Min(ClimbSpeed * dt, WallRemaining);
            // In a shaft the next landing can be directly overhead. Brace against
            // its underside until the player kicks away or runs out of stamina.
            float clearance = CeilingClearance();
            if (rise >= clearance)
            {
                rise = clearance;
                VelocityY = 0;
            }
            Y += rise;
            ClimbDistance += rise;
            Roof roof = course.Roofs[wall];
            if (Y >= roof.Height)
            {
                X += Direction * (Radius + 1);
                Land(roof.Height);
            }
        }

        private float CeilingClearance()
        {
            float head = Y + Height;
            float distance = float.MaxValue;
            foreach (Roof roof in course.Roofs)
                if (roof.Bottom >= head && roof.Intersects(X, Radius))
                    distance = Math.Min(distance, roof.Bottom - head);
            return distance;
        }

        private void MoveVertical(float dt)
        {
            VelocityY -= Gravity * dt;
            if (VelocityY > 0)
            {
                float rise = VelocityY * dt;
                float clearance = CeilingClearance();
                Y += Math.Min(rise, clearance);
                if (rise >= clearance) VelocityY = 0;
                return;
            }
            float previous = Y;
            Y += VelocityY * dt;
            Grounded = false;
            foreach (Roof roof in course.Roofs)
            {
                if (!roof.Intersects(X, Radius)) continue;
                if (previous >= roof.Height && Y <= roof.Height)
                {
                    Land(roof.Height);
                    break;
                }
            }
            if (Grounded)
            {
                Stamina = Math.Min(1f, Stamina + dt * 1.6f);
                if (Stamina >= 1) exhausted = Resting = false;
            }
        }

        private void Land(float height)
        {
            Y = lastGround = height;
            VelocityY = KickTime = 0;
            Grounded = true;
            wall = -1;
            grace = CoyoteTime;
        }
    }
}
