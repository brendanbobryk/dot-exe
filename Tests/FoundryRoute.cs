namespace DotExe
{
    // Jump each break in the catwalk, kick back at each tower, then kick again
    // off the inside face of the last shaft. No movement or stamina overrides.
    public static class FoundryRoute
    {
        public static Controls Input(Run run)
        {
            var p = run.Player;
            bool jump = false;
            if (p.Grounded)
            {
                if (p.Y == 0) jump = p.X >= 143 && p.X < 166;
                if (p.Y == 128) jump = p.X <= 289 && p.X > 266;
                if (p.Y == 256) jump = p.X >= 271 && p.X < 294;
            }
            if (p.OnWall)
            {
                if (p.Direction > 0 && p.X > 500)
                    jump = p.Y >= 72 && p.Y < 100 || p.Y >= 318 && p.Y < 350;
                if (p.Direction < 0 && p.X < 50) jump = p.Y >= 202;
                if (p.Direction < 0 && p.X > 430 && p.Y > 350) jump = p.StickTime < 0.07f;
            }
            return new Controls(jump: jump);
        }
    }
}
