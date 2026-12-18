namespace DotExe
{
    // A reproducible Rooftop Relay run. Each mark is one button press.
    public static class Route
    {
        private static readonly int[] JumpAt =
        {
            // Jump into the first wall, then let the runner approach the next two automatically.
            198, 355, 720, 930, 1415, 1610, 1754,
            1968, 2124, 2258, 2412, 2584, 2734
        };

        private static readonly int[] ThrowAt = { 480, 850, 1204, 1536, 1900, 2328, 2535, 2854 };

        public static Controls Input(Run run)
        {
            float x = run.Player.X;
            return new Controls(jump: Crosses(x, JumpAt), attack: Crosses(x, ThrowAt));
        }

        private static bool Crosses(float x, int[] marks)
        {
            float next = x + Runner.Speed * Run.Tick;
            foreach (int mark in marks)
                if (x < mark && next >= mark) return true;
            return false;
        }
    }
}
