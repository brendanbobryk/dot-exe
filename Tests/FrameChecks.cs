using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using DotExe;

// Check the same drawing commands the SpriteRenderer pool receives, without a GPU.
internal sealed class FrameChecks : IDisplay
{
    private readonly Dictionary<Sheet, (int width, int height)> sheets =
        new Dictionary<Sheet, (int, int)>();

    private int wallTop, wallColumn;
    private bool mirrored;

    private FrameChecks()
    {
        foreach (Sheet sheet in Enum.GetValues(typeof(Sheet)))
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Art", sheet + ".png");
            byte[] data = File.ReadAllBytes(path);
            // IHDR contains width and height in network byte order.
            sheets.Add(sheet, (BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(16, 4)),
                BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(20, 4))));
        }
    }

    public void Blit(Sheet sheet, int x, int y, int u, int v, int width, int height,
        uint tint, bool flip, int drawWidth, int drawHeight)
    {
        if (sheet == Sheet.Ninja && v == 80)
        {
            wallTop = y;
            wallColumn = u / 48;
            mirrored = flip;
        }
        var size = sheets[sheet];
        if (u < 0 || v < 0 || u + width > size.width || v + height > size.height ||
            width <= 0 || height <= 0 || drawWidth < 0 || drawHeight < 0)
            throw new InvalidOperationException($"Invalid {sheet} sprite at ({u}, {v}), {width} by {height}.");
    }

    public static void PlantedFoot()
    {
        var display = new FrameChecks();
        var run = new Run(Course.Foundry);
        run.Start();
        int prevPlant = 0, prevDirection = 0, prevLeg = -1, checkedTicks = 0;
        while (run.Phase == Phase.Running && run.Seconds < 25)
        {
            run.Step(FoundryRoute.Input(run));
            Runner p = run.Player;
            if (!p.OnWall || p.VelocityY == 0 || p.WallRemaining <= 12)
            {
                prevLeg = -1;
                continue;
            }
            display.wallColumn = -1;
            Ninja.Draw(display, run, 100, 200 - (int)Math.Round(p.Y));
            if (display.wallColumn < 0 || display.mirrored != (p.Direction < 0))
                throw new InvalidOperationException("Wall animation missing or facing the wrong way.");
            // The planted sole is centered on sprite row 17, 22, 27 or 32.
            int contact = display.wallTop + 17 + 5 * (display.wallColumn % 4);
            int leg = display.wallColumn / 4;
            if (leg == prevLeg && p.Direction == prevDirection)
            {
                if (contact != prevPlant) throw new InvalidOperationException("Supporting foot slid.");
                checkedTicks++;
            }
            prevPlant = contact;
            prevLeg = leg;
            prevDirection = p.Direction;
        }
        if (checkedTicks < 100) throw new InvalidOperationException("Missing wall contacts in replay.");
    }

    public static void SpriteBounds()
    {
        var stage = new Stage(new FrameChecks());
        foreach (var level in new[] { Course.Relay, Course.Foundry })
        foreach (var view in new[] { new Layout(480, 0, 480, 270), new Layout(584, 22, 562, 262) })
        {
            var run = new Run(level);
            stage.Draw(run, view, 0, 2500, default);
            run.Start();
            run.Pause();
            stage.Draw(run, view, 0, 2500, default);
            run.Start();
            while (run.Phase == Phase.Running && run.Seconds < 35)
            {
                run.Step(run.InFoundry ? FoundryRoute.Input(run) : Route.Input(run));
                if (run.Ticks % 2 == 0)
                    stage.Draw(run, view, run.Seconds, 0, new Aim { Active = true, X = 3, Y = 2 });
            }
            if (run.Phase != Phase.Finished) throw new InvalidOperationException("Missed finish frame.");
            stage.Draw(run, view, run.Seconds, run.Ticks, default);
        }
    }
}
