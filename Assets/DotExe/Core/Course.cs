namespace DotExe
{
    // Distances are in art pixels. Y increases upwards from the starting roof.
    public readonly struct Roof
    {
        public readonly int Left, Right, Height;

        public Roof(int left, int tiles, int height)
        {
            Left = left;
            Right = left + tiles * 32;
            Height = height;
        }
    }

    public static class Course
    {
        public const int Finish = 3152;
        public const int Start = 48;
        public const int KillDepth = 150;

        // The first climb is safe. A single gap introduces jumping before the first drone.
        public static readonly Roof[] Roofs =
        {
            new Roof(-160, 12, 0),  new Roof(224, 5, 42),  new Roof(432, 6, 42),
            new Roof(624, 4, 98),   new Roof(808, 5, 82),  new Roof(1016, 4, 88),
            new Roof(1144, 6, 40),  new Roof(1336, 4, 108), new Roof(1520, 4, 98),
            new Roof(1696, 3, 102), new Roof(1840, 6, 60), new Roof(2032, 4, 110),
            new Roof(2224, 3, 80),  new Roof(2320, 4, 140), new Roof(2496, 4, 134),
            new Roof(2680, 3, 110), new Roof(2824, 5, 120), new Roof(2984, 10, 176)
        };

        public static readonly int[] DroneSpawns = { 558, 913, 1244, 1582, 1948, 2389, 2580, 2916 };

        public static int RoofAt(float x)
        {
            for (int i = 0; i < Roofs.Length; i++)
                if (x >= Roofs[i].Left && x < Roofs[i].Right) return i;
            return -1;
        }
    }
}
