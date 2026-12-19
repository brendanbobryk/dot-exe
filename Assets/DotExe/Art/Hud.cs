using System;

namespace DotExe
{
    public sealed class Hud
    {
        private const uint Ink = 0x090d26ff;
        private const uint White = 0xf4faffff;
        private const uint Cyan = 0x55fff3ff;
        private const uint Pink = 0xff537cff;
        private readonly IDisplay canvas;

        public Hud(IDisplay display) => canvas = display;

        public void Draw(Run run, Layout view, int bestTicks, bool aiming)
        {
            int center = view.Center;
            if (run.Phase == Phase.Ready)
            {
                int brand = view.Width * 32 / 100;
                canvas.Blit(Sheet.Interface, brand - 127, 42, 0, 20, 248, 47);
                Banner(brand, 105, 151, 18, Ink);
                Text(brand - 61, 102, run.InFoundry ? "02" : "01", run.InFoundry ? 0xffbc74ff : Cyan);
                Text(brand - 42, 102, run.InFoundry ? "/  FOUNDRY TRIAL" : "/  ROOFTOP RELAY", White);
                StartButton(center - 72, view.ButtonY, "START RUN");
                CourseButton(run, view);
                if (bestTicks > 0) Best(center, view.Bottom - 10, bestTicks);
                return;
            }
            if (run.Seconds - run.HitTime < 0.12f) Box(0, 0, view.Width, Layout.Height, 0xff224659);
            if (run.Phase == Phase.Running)
            {
                Status(run, view);
                Banner(view.PauseX, 23, 28, 25, 0x0b0c24d9);
                Icon(3, view.PauseX, 23, White);
                Control(view.Turn, view.ButtonY, 0, "TURN", White);
                Control(view.Attack, view.ButtonY, 2, "STRIKE", aiming ? Cyan : White);
                Control(view.Jump, view.ButtonY, 1, "JUMP", Cyan);
                return;
            }

            Box(0, 0, view.Width, Layout.Height, 0x070621a6);
            Status(run, view);
            if (run.Phase == Phase.Paused)
            {
                Title(center, 74, "PAUSED", White);
                Centered(center, 111, run.InFoundry ? "CLIMB TO THE DIAGONAL ARROW" : "TAP STRIKE TO SLASH OR THROW", White);
                Centered(center, 126, run.InFoundry ? "JUMP TO KICK OFF THE WALL" : "DRAG TO AIM  /  RELEASE TO THROW", Cyan);
                StartButton(center, 167, "RESUME");
                Banner(center, 207, 100, 23, Ink);
                Centered(center, 204, "RESTART", White);
            }
            else
            {
                bool won = run.Phase == Phase.Finished;
                Title(center, 80, won ? "ACCESS GRANTED" : "SIGNAL LOST", won ? Cyan : Pink);
                if (won && bestTicks == run.Ticks) Centered(center, 121, "PERSONAL BEST", Cyan);
                else if (bestTicks > 0) Best(center, 125, bestTicks);
                else Centered(center, 121, run.Health == 0 ? "STRIKE BEFORE CONTACT" : "JUMP AT THE EDGE", White);
                StartButton(center, 165, won ? "RUN AGAIN" : "RETRY");
            }
            CourseButton(run, view);
        }

        private void CourseButton(Run run, Layout view)
        {
            int x = view.CourseButtonX(run.Phase);
            int y = view.CourseButtonY(run.Phase);
            uint tint = run.InFoundry ? Cyan : 0xffbc74ff;
            Banner(x, y, 132, 28, Ink);
            Banner(x, y - 1, 130, 26, tint);
            Banner(x, y - 1, 128, 24, Ink);
            Centered(x, y - 4, run.InFoundry ? "01  ROOFTOPS  >" : "02  FOUNDRY  >", tint);
        }

        private void Status(Run run, Layout view)
        {
            int x = view.Left + 10;
            canvas.Blit(Sheet.Interface, x, 10, 52, 126, 104, 28, 0x0b0c24df, false, 91, 28);
            Icon(5, x + 12, 19, Pink);
            Icon(6, x + 12, 30, Cyan);
            for (int i = 0; i < Run.MaxHealth; i++)
                Box(x + 22 + i * 21, 16, 19, 6, i < run.Health ? Pink : 0x53304eff);
            Box(x + 22, 28, 61, 4, 0x293255ff);
            Box(x + 22, 28, (int)(61 * run.Player.Stamina), 4, Cyan);
            Banner(view.Center, 23, 118, 26, 0x0b0c24e8);
            Time(view.Center - 41, 16, run.Ticks, 2);
            float progress = run.Progress;
            Box(view.Center - 51, 35, 102, 2, 0x394674ff);
            Box(view.Center - 51, 35, Math.Min(102, (int)(102 * progress)), 2, Cyan);
        }

        private void Control(int x, int y, int icon, string label, uint tint)
        {
            canvas.Blit(Sheet.Interface, x - 24, y - 22, 0, 96, 48, 44, tint & 0xffffff90);
            canvas.Blit(Sheet.Interface, x - 23, y - 21, 0, 96, 48, 44, 0x0b0e26ed, false, 46, 42);
            Icon(icon, x, y - 6, tint);
            Centered(x, y + 7, label, tint);
        }

        private void StartButton(int x, int y, string label)
        {
            Banner(x, y + 3, 134, 29, Ink);
            Banner(x, y + 2, 130, 26, 0x1295b5ff);
            Banner(x, y - 1, 130, 26, Cyan);
            Icon(4, x - 42, y - 1, Ink);
            Centered(x + 9, y - 4, label, Ink);
        }

        private void Best(int x, int y, int ticks)
        {
            Banner(x, y, 101, 13, Ink);
            Text(x - 39, y - 3, "BEST", Cyan);
            Time(x - 1, y - 3, ticks, 1);
        }

        private void Time(int x, int y, int ticks, int scale)
        {
            int value = (int)Math.Min(599999, (long)ticks * 100 / Run.TicksPerSecond);
            Glyph(x, y, (char)('0' + value / 60000), White, scale);
            Glyph(x + scale * 6, y, (char)('0' + value / 6000 % 10), White, scale);
            Glyph(x + scale * 11, y, ':', Cyan, scale);
            Glyph(x + scale * 16, y, (char)('0' + value / 100 % 60 / 10), White, scale);
            Glyph(x + scale * 22, y, (char)('0' + value / 100 % 10), White, scale);
            Glyph(x + scale * 27, y, '.', Cyan, scale);
            Glyph(x + scale * 32, y, (char)('0' + value / 10 % 10), Cyan, scale);
            Glyph(x + scale * 38, y, (char)('0' + value % 10), Cyan, scale);
        }

        private void Title(int x, int y, string label, uint tint)
        {
            int left = x - (label.Length * 18 - 3) / 2;
            Text(left, y + 3, label, Ink, 3);
            Text(left, y, label, tint, 3);
        }

        private void Centered(int x, int y, string label, uint tint) =>
            Text(x - (label.Length * 6 - 1) / 2, y, label, tint);

        private void Text(int x, int y, string label, uint tint, int scale = 1)
        {
            foreach (char c in label)
            {
                if (c != ' ') Glyph(x, y, c, tint, scale);
                x += 6 * scale;
            }
        }

        private void Glyph(int x, int y, char c, uint tint, int scale)
        {
            int glyph = c - 32;
            canvas.Blit(Sheet.Interface, x, y, glyph % 32 * 8, glyph / 32 * 8, 5, 7,
                tint, false, 5 * scale, 7 * scale);
        }

        private void Banner(int x, int y, int width, int height, uint tint) =>
            canvas.Blit(Sheet.Interface, x - width / 2, y - height / 2, 52, 96, 136, 26, tint, false, width, height);

        private void Icon(int index, int x, int y, uint color) =>
            canvas.Blit(Sheet.Interface, x - 12, y - 10, index * 24, 72, 24, 20, color);

        private void Box(int x, int y, int width, int height, uint tint)
        {
            if (width > 0) canvas.Blit(Sheet.Interface, x, y, 255, 0, 1, 1, tint, false, width, height);
        }
    }
}
