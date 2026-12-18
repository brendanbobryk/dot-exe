namespace DotExe
{
    // Distances are in art pixels. Y increases upwards from the starting roof.
    public readonly struct Roof
    {
        public readonly int Left, Right, Height, Bottom;

        public Roof(int left, int tiles, int height, int bottom = int.MinValue)
        {
            Left = left;
            Right = left + tiles * 32;
            Height = height;
            Bottom = bottom;
        }

        public bool ContainsX(float x) => x >= Left && x < Right;
        public bool Intersects(float x, float halfWidth) => x + halfWidth > Left && x - halfWidth < Right;
    }

    public sealed class Course
    {
        public const int Start = 48;
        public const int KillDepth = 150;

        public readonly int Finish, FinishHeight;
        public readonly Roof[] Roofs;
        public readonly int[] DroneSpawns;

        private Course(int finish, Roof[] roofs, int[] drones)
        {
            Finish = finish;
            Roofs = roofs;
            FinishHeight = roofs[roofs.Length - 1].Height;
            DroneSpawns = drones;
        }

        // The first climb is safe. A single gap introduces jumping before the first drone.
        public static readonly Course Relay = new Course(3152, new[]
        {
            new Roof(-160, 12, 0),  new Roof(224, 5, 42),  new Roof(432, 6, 42),
            new Roof(624, 4, 98),   new Roof(808, 5, 82),  new Roof(1016, 4, 88),
            new Roof(1144, 6, 40),  new Roof(1336, 4, 108), new Roof(1520, 4, 98),
            new Roof(1696, 3, 102), new Roof(1840, 6, 60), new Roof(2032, 4, 110),
            new Roof(2224, 3, 80),  new Roof(2320, 4, 140), new Roof(2496, 4, 134),
            new Roof(2680, 3, 110), new Roof(2824, 5, 120), new Roof(2984, 10, 176)
        }, new[] { 558, 913, 1244, 1582, 1948, 2389, 2580, 2916 });

        // An optional wall-jump trial. Catwalks have solid undersides. Each 88-pixel
        // shaft is narrow enough to reach the opposite side while still above takeoff.
        public static readonly Course Foundry = new Course(696, new[]
        {
            new Roof(-160, 10, 0), new Roof(232, 9, 0),                // right
            new Roof(272, 5, 128, 96), new Roof(40, 5, 128, 96),      // left
            new Roof(-56, 3, 352, 96),                               // west wall
            new Roof(128, 5, 256, 224), new Roof(360, 5, 256, 224),  // right
            new Roof(368, 2, 544, 352),                              // inner stack
            new Roof(520, 10, 440)                                   // east wall and exit
        }, System.Array.Empty<int>());

        public bool IsSolid(float x, float y)
        {
            foreach (var roof in Roofs)
                if (roof.ContainsX(x) && y < roof.Height && y >= roof.Bottom) return true;
            return false;
        }
    }
}
