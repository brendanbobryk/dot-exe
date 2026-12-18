using System;

namespace DotExe
{
    public sealed class Runner
    {
        public const float Speed = 126f;
        public const float ClimbSpeed = 104f;
        public const float StickWindow = 0.14f;
        public const float Height = 24f;
        private const float Radius = 6f;
        private const float JumpSpeed = 288f;
        private const float Gravity = 734f;
        private const float CoyoteTime = 0.075f;
        private const float JumpBuffer = 0.10f;

        public float X { get; private set; } = Course.Start;
        public float Y { get; private set; }
        public float VelocityY { get; private set; }
        public int Direction { get; private set; } = 1;
        public float Stamina { get; private set; } = 1f;
        public bool Grounded { get; private set; } = true;
        public bool OnWall => wall >= 0;
        public bool Sticking => OnWall && stickLeft > 0;

        private int wall = -1;
        private float grace, jumpLeft, stickLeft;

        // Returns true once for each takeoff, including buffered jumps.
        public bool Step(float dt, bool turn, bool jump)
        {
            if (jump) jumpLeft = JumpBuffer;
            // Two thumbs can land on the same tick. A wall jump already turns us.
            if (turn && !(OnWall && jumpLeft > 0))
            {
                Direction *= -1;
                wall = -1;
            }
            bool tookOff = jumpLeft > 0 && (Grounded || grace > 0 || OnWall);
            if (tookOff)
            {
                if (OnWall) Direction *= -1;
                VelocityY = JumpSpeed;
                Grounded = false;
                wall = -1;
                grace = jumpLeft = 0f;
            }
            jumpLeft -= dt;
            grace -= dt;

            if (!OnWall) MoveAcross(dt);
            if (OnWall)
            {
                MoveOnWall(dt);
                return tookOff;
            }

            float previous = Y;
            VelocityY -= Gravity * dt;
            Y += VelocityY * dt;
            Grounded = false;
            if (VelocityY <= 0)
            {
                // On the way down the feet must cross the top of a roof.
                foreach (Roof roof in Course.Roofs)
                {
                    if (X + Radius <= roof.Left || X - Radius >= roof.Right ||
                        previous < roof.Height || Y > roof.Height) continue;
                    Land(roof.Height);
                    break;
                }
            }
            if (Grounded) Stamina = Math.Min(1f, Stamina + dt * 1.6f);
            return tookOff;
        }

        private void MoveAcross(float dt)
        {
            float target = X + Speed * Direction * dt;
            for (int index = 0; index < Course.Roofs.Length; index++)
            {
                Roof roof = Course.Roofs[index];
                if (Y >= roof.Height) continue;
                float edge = Direction > 0 ? roof.Left - Radius : roof.Right + Radius;
                if ((X - edge) * Direction > 0 || (target - edge) * Direction < 0) continue;
                // A missed gap is fatal once the entire character drops below the lip.
                if (Stamina <= 0 || (Y + Height < roof.Height && !Grounded && VelocityY < 0 &&
                    grace <= 0 && Course.RoofAt(X) < 0))
                {
                    X = edge;
                    return;
                }
                X = edge;
                wall = index;
                stickLeft = Grounded ? 0f : StickWindow;
                Grounded = false;
                grace = VelocityY = 0;
                return;
            }
            X = Math.Max(0, target);
        }

        private void MoveOnWall(float dt)
        {
            if (stickLeft > 0f)
            {
                stickLeft -= dt;
                return;
            }
            if (Stamina > 0)
            {
                VelocityY = ClimbSpeed;
                Stamina = Math.Max(0, Stamina - dt * 1.15f);
            }
            else
            {
                VelocityY = 0;
                wall = -1;
                return;
            }

            Y += VelocityY * dt;
            Roof roof = Course.Roofs[wall];
            if (Y >= roof.Height)
            {
                X += Direction * (Radius + 1);
                Land(roof.Height);
            }
        }

        private void Land(float height)
        {
            Y = height;
            VelocityY = 0;
            Grounded = true;
            wall = -1;
            grace = CoyoteTime;
        }
    }
}
