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
        var size = sheets[sheet];
        if (u < 0 || v < 0 || u + width > size.width || v + height > size.height ||
            width <= 0 || height <= 0 || drawWidth < 0 || drawHeight < 0)
            throw new InvalidOperationException($"Invalid {sheet} sprite at ({u}, {v}), {width} by {height}.");
    }

    public static void SpriteBounds()
    {
        var stage = new Stage(new FrameChecks());
        foreach (var view in new[] { new Layout(480, 0, 480, 270), new Layout(584, 22, 562, 262) })
        {
            var run = new Run();
            stage.Draw(run, view, 0, 2500, default);
            run.Start();
            run.Pause();
            stage.Draw(run, view, 0, 2500, default);
            run.Start();
            while (run.Phase == Phase.Running && run.Seconds < 35)
            {
                run.Step(Route.Input(run));
                if (run.Ticks % 2 == 0)
                    stage.Draw(run, view, run.Seconds, 0, new Aim { Active = true, X = 3, Y = 2 });
            }
            if (run.Phase != Phase.Finished) throw new InvalidOperationException("Missed finish frame.");
            stage.Draw(run, view, run.Seconds, run.Ticks, default);
        }
    }
}
