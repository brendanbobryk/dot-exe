using System;

namespace DotExe
{
    public sealed class Stage
    {
        private readonly IDisplay screen;
        private readonly Hud hud;
        private int cameraX, baseline, width;

        public Stage(IDisplay display)
        {
            screen = display;
            hud = new Hud(display);
        }

        public void Draw(Run run, Layout layout, float seconds, int bestTicks, Aim aim)
        {
            width = layout.Width;
            cameraX = Round(run.Player.X) - width * 30 / 100;
            baseline = 194 + Round(run.CameraHeight);
            screen.Blit(Sheet.Sky, 0, 0, 0, 0, 640, 270);
            int scroll = -(Round(run.Player.X - Course.Start) / 5 % 640);
            if (scroll > 0) scroll -= 640;
            const uint dusk = 0xdddeffff;
            screen.Blit(Sheet.City, scroll, 0, 0, 0, 640, 270, dusk);
            if (scroll + 640 < width) screen.Blit(Sheet.City, scroll + 640, 0, 0, 0, 640, 270, dusk);
            DrawRoofs();
            DrawDrones(run, seconds);
            DrawRunner(run, seconds, aim);
            hud.Draw(run, layout, bestTicks, aim.Active);
        }

        private void DrawRoofs()
        {
            for (int i = 0; i < Course.Roofs.Length; i++)
            {
                Roof roof = Course.Roofs[i];
                int top = baseline - roof.Height;
                int left = roof.Left - cameraX;
                int right = roof.Right - cameraX;
                if (left > width || right < 0) continue;
                int col = 0;
                for (int x = left; x < right; x += 32, col++)
                {
                    if (x < -32 || x > width) continue;
                    for (int y = top, row = 0; y < Layout.Height; y += 32, row++)
                    {
                        int tile = col == 0 ? 0 : x == right - 32 ? 4 : 1 + (col + i + row * 2) % 3;
                        screen.Blit(Sheet.Rooftops, x, y, tile * 32, row == 0 ? 0 : (1 + row % 2) * 32, 32, 32);
                    }
                }
                if (i == Course.Roofs.Length - 1)
                {
                    screen.Blit(Sheet.Rooftops, Course.Finish - cameraX - 48, top - 96, 160, 0, 96, 96);
                    continue;
                }
                if (i == 0)
                {
                    Prop(left + 116, top, 0);
                    Prop(left + 132, top, 1);
                    Prop(left + 260, top, 4);
                }
                else if (i % 2 == 1) Prop(left + 12, top, i / 2 % 4);
                var next = Course.Roofs[i + 1];
                if (roof.Right == next.Left && next.Height > roof.Height)
                    Prop(right - 40, top, 5);
                else if (next.Left > roof.Right && (i == 1 || i % 3 == 2))
                    Prop(right - 36, top, 4);
            }
        }

        private void Prop(int x, int top, int index)
        {
            screen.Blit(Sheet.Rooftops, x, top - 32, index * 32, 96, 32, 32);
        }

        private void DrawDrones(Run run, float seconds)
        {
            foreach (Drone drone in run.Drones)
            {
                int x = Round(drone.X) - cameraX;
                if (x < -24 || x > width + 24) continue;
                int y = baseline - Round(drone.Y);
                if (drone.Alive)
                {
                    y += Round(2 * Math.Sin(seconds * 5 + drone.X));
                    Actor(x, y - 16, 2, (int)(seconds * 10) % 4);
                }
                else
                {
                    int frame = (int)((run.Seconds - drone.DestroyedAt) * 16);
                    if (frame < 4) Actor(x, y - 16, 2, frame + 4);
                }
            }
            if (run.ShotActive)
                Actor(Round(run.ShotX) - cameraX, baseline - Round(run.ShotY) - 16, 3, 0, run.ShotLeft);
        }

        private void DrawRunner(Run run, float seconds, Aim aim)
        {
            Runner player = run.Player;
            int x = Round(player.X) - cameraX;
            int top = baseline - Round(player.Y) - 32;
            int row = 1, frame = 5;
            bool flip = player.Direction < 0;
            float afterHit = run.Seconds - run.HitTime;
            if (afterHit < 0.14f) frame = 6;
            else if (run.Pose != ActionPose.None)
            {
                frame = run.Pose == ActionPose.Throw ? 4 : 7;
                flip = run.AttackDirection < 0;
            }
            else if (player.OnWall) frame = player.Sticking ? 3 : 2;
            else if (!player.Grounded) frame = player.VelocityY > 0 ? 0 : 1;
            else if (run.Phase != Phase.Ready && run.Phase != Phase.Finished)
            {
                row = 0;
                frame = (int)(seconds * 16) % 8;
            }

            screen.Blit(Sheet.Interface, x - 24, top - 4, 208, 96, 48, 48, 0x31fff9ff);
            if (row == 0)
            {
                for (int j = 0; j < 3; j++)
                {
                    int age = (int)(seconds * 120 + j * 11) % 31;
                    int px = x - player.Direction * (age + 3);
                    screen.Blit(Sheet.Interface, px, top + 30 - age / 6, 255, 0, 1, 1,
                        0x5efffbc6, false, 1 + j * 2, 1);
                }
            }
            uint color = afterHit < 0.85f && (int)(seconds * 12) % 2 == 0 ? 0xffffff77 : 0xffffffff;
            Actor(x, top, row, frame, flip, color);
            if (afterHit < 0.2f) Actor(x, top, 3, (int)(afterHit * 20) + 1);
            if (aim.Active)
            {
                float length = (float)Math.Sqrt(aim.X * aim.X + aim.Y * aim.Y);
                float dx = length > 0 ? aim.X / length : player.Direction;
                float dy = length > 0 ? aim.Y / length : 0;
                for (int distance = 18; distance <= 54; distance += 9)
                    screen.Blit(Sheet.Interface, x + Round(dx * distance) - 1, top + 18 - Round(dy * distance),
                        255, 0, 1, 1, 0xabfffbff, false, 2, 2);
                screen.Blit(Sheet.Interface, x + Round(dx * 68) - 12, top + 9 - Round(dy * 68), 192, 72, 24, 20);
            }
        }

        private void Actor(int center, int top, int row, int column, bool flip = false, uint tint = 0xffffffff)
        {
            screen.Blit(Sheet.Actors, center - 24, top, column * 48, row * 32, 48, 32, tint, flip);
        }

        private static int Round(double x) => (int)Math.Round(x);
    }
}
