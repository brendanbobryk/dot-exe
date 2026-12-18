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
            float x = run.Player.X;
            if (run.InFoundry)
            {
                // Keep both sides of each shaft in view, including during a reversal.
                float offset = Math.Min(0.65f, 0.30f + (x - Course.Start) * 0.00075f);
                cameraX = Round(x - width * offset);
                baseline = 186 + Round(run.CameraHeight);
                Background(Sheet.Foundry, Sheet.Works, x, 0xffffffff, 0xffffffff);
                DrawRoofs(run.Level, Sheet.Girders, run.Phase == Phase.Ready);
                DrawFoundrySigns(run.Phase == Phase.Ready);
            }
            else
            {
                cameraX = Round(x) - width * 30 / 100;
                baseline = 194 + Round(run.CameraHeight);
                Background(Sheet.Sky, Sheet.City, x, 0xdec8e2ff, 0xc7c8edff);
                DrawRoofs(run.Level, Sheet.Rooftops, false);
            }
            DrawDrones(run, seconds);
            DrawRunner(run, seconds, aim);
            hud.Draw(run, layout, bestTicks, aim.Active);
        }

        private void Background(Sheet sky, Sheet city, float x, uint skyTint, uint cityTint)
        {
            screen.Blit(sky, 0, 0, 0, 0, 640, 270, skyTint);
            int scroll = -(Round(x - Course.Start) / 5 % 640);
            if (scroll > 0) scroll -= 640;
            screen.Blit(city, scroll, 0, 0, 0, 640, 270, cityTint);
            if (scroll + 640 < width) screen.Blit(city, scroll + 640, 0, 0, 0, 640, 270, cityTint);
        }

        private void DrawRoofs(Course level, Sheet tiles, bool groundOnly)
        {
            for (int i = 0; i < level.Roofs.Length; i++)
            {
                Roof roof = level.Roofs[i];
                if (groundOnly && roof.Height > 0) continue;
                int top = baseline - roof.Height;
                int left = roof.Left - cameraX;
                int right = roof.Right - cameraX;
                int bottom = roof.Bottom == int.MinValue ? int.MaxValue : baseline - roof.Bottom;
                if (left > width || right < 0 || bottom < 0 || top > Layout.Height + 96) continue;
                int col = 0;
                for (int x = left; x < right; x += 32, col++)
                {
                    if (x < -32 || x > width) continue;
                    for (int y = top, row = 0; y < Math.Min(bottom, Layout.Height); y += 32, row++)
                    {
                        if (y <= -32) continue;
                        int tile = col == 0 ? 0 : x == right - 32 ? 4 : 1 + (col + i + row * 2) % 3;
                        int strip = row == 0 ? 0 : tiles == Sheet.Rooftops ? 1 + row % 2 : y + 32 == bottom ? 2 : 1;
                        screen.Blit(tiles, x, y, tile * 32, strip * 32, 32, 32);
                    }
                }
                if (i == level.Roofs.Length - 1)
                {
                    screen.Blit(tiles, level.Finish - cameraX - 48, top - 96, 160, 0, 96, 96);
                    continue;
                }
                if (tiles != Sheet.Rooftops) continue;
                if (i == 0)
                {
                    Prop(left + 116, top, 0);
                    Prop(left + 132, top, 1);
                    Prop(left + 260, top, 4);
                }
                else if (i % 2 == 1) Prop(left + 12, top, i / 2 % 4);
                var next = level.Roofs[i + 1];
                if (roof.Right == next.Left && next.Height > roof.Height)
                    Prop(right - 40, top, 5);
                else if (next.Left > roof.Right && (i == 1 || i % 3 == 2))
                    Prop(right - 36, top, 4);
            }
        }

        private void Prop(int x, int top, int index) =>
            screen.Blit(Sheet.Rooftops, x, top - 32, index * 32, 96, 32, 32);

        private void DrawFoundrySigns(bool groundOnly)
        {
            void Sign(int x, int floor, int tile, bool flip = false) =>
                screen.Blit(Sheet.Girders, x - cameraX, baseline - floor - 32, tile * 32, 96, 32, 32,
                    0xffffffff, flip);
            Sign(-36, 0, 0);
            Sign(-12, 0, 2);
            Sign(121, 0, 4);
            Sign(246, 0, 1);
            Sign(465, 0, 5);
            if (groundOnly) return;
            Sign(520, 68, 6);
            Sign(277, 128, 4, true);
            Sign(138, 128, 2);
            Sign(63, 128, 5);
            Sign(8, 196, 6, true);
            Sign(248, 256, 4);
            Sign(465, 256, 5);
            Sign(520, 316, 6);
            Sign(400, 364, 6, true);
            Sign(552, 440, 7);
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
            Ninja.Draw(screen, run, x, top + 32);
            float afterHit = run.Seconds - run.HitTime;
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
