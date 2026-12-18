namespace DotExe
{
    // A reproducible run for tests and capture. Each mark is one button press.
    public static class Route
    {
        private static readonly int[] JumpAt =
        {
            202, 368, 568, 733, 944, 1436, 1624, 1768,
            1976, 2140, 2264, 2424, 2600, 2752, 2929
        };

        private static readonly int[] ThrowAt = { 480, 848, 1190, 1545, 1888, 2328, 2535, 2854 };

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
