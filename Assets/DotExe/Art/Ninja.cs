using System;

namespace DotExe
{
    // The ground anchor is at (24,40). In a wall pose, the sole touches the
    // surface at x=30 and the runner's center of mass is at y=24.
    internal static class Ninja
    {
        public static void Draw(IDisplay screen, Run run, int x, int feet)
        {
            var player = run.Player;
            int top = feet - 40;
            int row = 1, frame = 2;
            bool flip = player.Direction < 0;
            float afterHit = run.Seconds - run.HitTime;
            if (player.OnWall)
            {
                top += 4;
                row = 3;
                if (player.Sticking || player.VelocityY == 0)
                    frame = player.StickTime > Runner.StickWindow / 2 ? 4 : 5;
                else if (player.WallRemaining <= 12) frame = player.WallRemaining > 6 ? 6 : 7;
                else
                {
                    // Each boot moves down 5 px in the art per frame. Match that to
                    // the distance climbed so the supporting foot stays on one spot.
                    row = 2;
                    int rise = (int)Math.Round(player.Y) - (int)Math.Round(player.Y - player.ClimbDistance);
                    int step = (rise + 2) / 5;
                    frame = step % 8;
                    top += rise - step * 5;
                    int contact = top + 17 + frame % 4 * 5;
                    int surface = x + player.Direction * 6;
                    if (frame % 4 == 0)
                        screen.Blit(Sheet.Interface, surface - (flip ? 0 : 4), contact, 255, 0, 1, 1,
                            0xffd08bff, false, 4, 1);
                }
            }
            else if (player.ApproachingWall)
            {
                row = 3;
                frame = Math.Min(3, (int)(4 * player.HopProgress));
            }
            else if (afterHit < 0.14f) frame = 5;
            else if (run.Pose != ActionPose.None)
            {
                frame = run.Pose == ActionPose.Throw ? 3 : 4;
                flip = run.AttackDirection < 0;
            }
            else if (player.KickTime > 0) frame = 6;
            else if (!player.Grounded) frame = player.VelocityY > 0 ? 0 : 1;
            else if (run.Phase != Phase.Ready && run.Phase != Phase.Finished && !player.Resting)
            {
                row = 0;
                frame = (int)(player.RunDistance / 8) % 8;
                for (int j = 0; j < 3; j++)
                {
                    int age = (int)(player.RunDistance + j * 11) % 31;
                    int px = x - player.Direction * (age + 3);
                    screen.Blit(Sheet.Interface, px, feet - 2 - age / 6, 255, 0, 1, 1,
                        0x86f6f5b6, false, 1 + j * 2, 1);
                }
            }

            int halo = player.OnWall ? -player.Direction * 7 : 0;
            screen.Blit(Sheet.Interface, x + halo - 24, feet - 38, 208, 96, 48, 48, 0x6ce2ffff);
            uint color = afterHit < 0.85f && (int)(run.Seconds * 12) % 2 == 0 ? 0xffffff77 : 0xffffffff;
            screen.Blit(Sheet.Ninja, x - 24, top, frame * 48, row * 40, 48, 40, color, flip);
        }
    }
}
