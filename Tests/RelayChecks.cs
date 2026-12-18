using System;
using System.Linq;
using DotExe;

// Exercise the same fixed ticks and input packets as the game, without Unity.
internal static class RelayChecks
{
    private static void Main()
    {
        Action[] checks =
        {
            PauseAndResume, Turn, WallRun, WallStick, WallJump, SimultaneousWallJump, JumpTiming,
            TapSlash, DirectedThrow, AimAssist, DamageAndCrash, FallAndRestart, Finish,
            FrameChecks.SpriteBounds
        };
        foreach (Action check in checks)
        {
            check();
            Console.WriteLine($"PASS {check.Method.Name}");
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static Run Started()
    {
        var run = new Run();
        run.Start();
        return run;
    }

    private static Cue AdvanceTo(Run run, Func<bool> reached, Func<Run, Controls> input = null)
    {
        Cue cues = Cue.None;
        while (!reached())
        {
            if (run.Phase != Phase.Running || run.Seconds > 35)
                throw new InvalidOperationException($"Unexpected {run.Phase} at tick {run.Ticks}, " +
                    $"position ({run.Player.X:F1}, {run.Player.Y:F1}).");
            cues |= run.Step(input == null ? default : input(run));
        }
        return cues;
    }

    private static void PauseAndResume()
    {
        var run = new Run();
        var press = new Controls(jump: true, attack: true);
        Check(run.Step(press) == Cue.None && run.Ticks == 0, "Ready must wait for start.");
        run.Start();
        run.Step(press);
        run.Pause();
        float y = run.Player.Y, shot = run.ShotX;
        for (int i = 0; i < 120; i++)
            Check(run.Step(new Controls(turn: true)) == Cue.None, "Paused input fired a cue.");
        Check(run.Phase == Phase.Paused && run.Ticks == 1 && run.Player.Y == y &&
              run.ShotX == shot, "Pause must freeze the clock, player and shot.");
        run.Start();
        run.Step(default);
        Check(run.Ticks == 2 && run.Player.Y > y && run.ShotX > shot, "Resume must keep momentum.");
    }

    private static void Turn()
    {
        var run = Started();
        var turn = new Controls(turn: true);
        run.Step(turn);
        run.Step(default);
        Check(run.Player.Direction == -1 && run.Player.X < Course.Start, "Turn must persist.");
        run.Step(turn);
        Check(run.Player.Direction == 1, "Second turn must face right.");
    }

    private static void WallRun()
    {
        var run = Started();
        var p = run.Player;
        AdvanceTo(run, () => p.OnWall);
        Check(!p.Sticking && p.Y > 0, "Running into a wall must start climbing immediately.");
        AdvanceTo(run, () => p.Grounded);
        Check(p.Y == Course.Roofs[1].Height && p.Stamina < 1, "Climb must cost stamina.");
        AdvanceTo(run, () => p.Stamina == 1);
        Check(p.Grounded && p.X < Course.Roofs[1].Right, "Stamina must recover on the roof.");
    }

    private static Run FirstStick()
    {
        var run = Started();
        var p = run.Player;
        AdvanceTo(run, () => p.OnWall, Route.Input);
        Check(p.Sticking && !p.Grounded && p.Y > 0, "Airborne contact must stick.");
        return run;
    }

    private static void WallStick()
    {
        var run = FirstStick();
        var p = run.Player;
        float height = p.Y;
        int start = run.Ticks;
        AdvanceTo(run, () => !p.Sticking);
        Check(Math.Abs((run.Ticks - start) * Run.Tick - Runner.StickWindow) <= Run.Tick &&
              p.Y == height && p.Stamina == 1, "Wall stick must hold position without draining stamina.");
        run.Step(default);
        Check(p.OnWall && p.Y > height && p.Stamina < 1, "Stick must lead into a climb.");
    }

    private static void WallJump()
    {
        var run = FirstStick();
        var p = run.Player;
        float x = p.X, y = p.Y;
        Cue cue = run.Step(new Controls(jump: true));
        Check(cue.HasFlag(Cue.Jump) && !p.OnWall && p.Direction == -1 && p.X < x && p.Y > y,
            "Wall jump must launch up and away.");
    }

    private static void JumpTiming()
    {
        var run = Started();
        var p = run.Player;
        AdvanceTo(run, () => !p.Grounded && !p.OnWall);
        var jump = new Controls(jump: true);
        Check(run.Step(jump).HasFlag(Cue.Jump), "Jump just after the ledge should count.");
        Check(!run.Step(jump).HasFlag(Cue.Jump), "No second jump in midair.");
        AdvanceTo(run, () => p.VelocityY < 0 && p.Y < Course.Roofs[2].Height + 8);
        Check(!run.Step(jump).HasFlag(Cue.Jump), "Buffered jump must wait for landing.");
        AdvanceTo(run, () => p.Grounded);
        Check(run.Step(default).HasFlag(Cue.Jump), "Buffered jump lost on landing.");
    }

    private static void SimultaneousWallJump()
    {
        var run = FirstStick();
        var cue = run.Step(new Controls(turn: true, jump: true));
        Check(cue.HasFlag(Cue.Jump) && run.Player.Direction == -1 && run.Player.VelocityY > 0,
            "Turn and Jump together should still launch away from the wall.");
    }

    private static Controls NoAttack(Run run) => new Controls(jump: Route.Input(run).Jump);

    private static Run ApproachDrone(int distance)
    {
        var run = Started();
        AdvanceTo(run, () => run.Drones[0].X - run.Player.X <= distance, NoAttack);
        return run;
    }

    private static void TapSlash()
    {
        var run = ApproachDrone(28);
        var tap = new Controls(attack: true);
        Cue cue = run.Step(tap);
        Check(cue.HasFlag(Cue.Strike | Cue.Hit) && run.Pose == ActionPose.Slash &&
              !run.Drones[0].Alive && !run.ShotActive, "Close tap must slash.");
        Check(!run.Step(tap).HasFlag(Cue.Strike), "Cooldown must prevent another attack.");
    }

    private static void DirectedThrow()
    {
        var run = ApproachDrone(28);
        run.Step(new Controls(attack: true, aimX: -4, aimY: 3));
        Check(run.Pose == ActionPose.Throw && run.ShotActive && run.Drones[0].Alive,
            "Dragging near an enemy must still throw.");
        Check(run.Player.Direction == 1 && run.AttackDirection == -1 &&
              run.ShotX < run.Player.X && run.ShotY > run.Player.Y + 13,
            "A backward throw should travel up and left without turning the player.");
    }

    private static void AimAssist()
    {
        static bool Hit(bool assist, float slope)
        {
            var run = ApproachDrone(78);
            run.AimAssist = assist;
            run.Step(new Controls(attack: true, aimX: 1, aimY: slope));
            return AdvanceTo(run, () => !run.ShotActive).HasFlag(Cue.Hit);
        }

        Check(Hit(false, 0.09f), "Accurate manual aim missed.");
        Check(!Hit(false, 0.30f) && Hit(true, 0.30f), "Only assisted aim should correct a near miss.");
        Check(!Hit(true, 0.8f), "Assist should ignore targets outside its cone.");
    }

    private static void DamageAndCrash()
    {
        var run = ApproachDrone(28);
        Cue first = AdvanceTo(run, () => run.Player.X > run.Drones[0].X + 16);
        Check(first.HasFlag(Cue.Damage) && run.Health == Run.MaxHealth - 1,
            "Crossing one drone should cost exactly one health.");
        Cue last = AdvanceTo(run, () => run.Phase == Phase.Crashed, NoAttack);
        Check(last.HasFlag(Cue.Crash) && run.Health == 0, "Zero health must end the run.");
    }

    private static void FallAndRestart()
    {
        var run = Started();
        Cue cues = AdvanceTo(run, () => run.Phase == Phase.Crashed);
        Check(cues.HasFlag(Cue.Crash) && run.Player.Y < Course.Roofs[1].Height - Course.KillDepth &&
              run.Health == Run.MaxHealth, "Missing the gap must end the run at the kill depth.");
        run.Start();
        Check(run.Phase == Phase.Crashed, "A crash cannot be resumed.");

        var retry = Started();
        Check(retry.Ticks == 0 && retry.Player.X == Course.Start && retry.Health == Run.MaxHealth &&
              retry.Player.Stamina == 1 && retry.Drones.All(d => d.Alive), "Retry must start fresh.");
        Check(retry.Step(new Controls(jump: true)).HasFlag(Cue.Jump), "Retry ignored player input.");
    }

    private static void Finish()
    {
        var run = Started();
        int throws = 0, hits = 0;
        while (run.Phase == Phase.Running && run.Seconds < 35)
        {
            Cue cue = run.Step(Route.Input(run));
            if (cue.HasFlag(Cue.Strike) && run.Pose == ActionPose.Throw) throws++;
            if (cue.HasFlag(Cue.Hit)) hits++;
            Check(cue.HasFlag(Cue.Finish) == (run.Phase == Phase.Finished), "Incorrect finish cue.");
        }
        Check(run.Phase == Phase.Finished && run.Player.X >= Course.Finish, "Route did not finish.");
        Check(run.Health == Run.MaxHealth && throws == run.Drones.Length && hits == throws &&
              run.Drones.All(d => !d.Alive), "Route must clear each drone with one throw and no damage.");
        int ticks = run.Ticks;
        run.Start();
        Check(run.Step(default) == Cue.None && run.Ticks == ticks, "Finish time must stay fixed.");
        Console.WriteLine($"Course completed in {run.Seconds:F3}s ({ticks} ticks), {hits} hits, {run.Health} HP.");
    }
}
