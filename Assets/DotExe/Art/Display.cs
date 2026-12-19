namespace DotExe
{
    public enum Sheet { Sky, City, Rooftops, Actors, Interface, Ninja, Foundry, Works, Girders }

    // Both screen and atlas coordinates start at the top left. Color is RGBA.
    public interface IDisplay
    {
        void Blit(Sheet sheet, int x, int y, int u, int v, int width, int height,
            uint tint = 0xffffffff, bool flip = false, int drawWidth = 0, int drawHeight = 0);
    }

    public readonly struct Layout
    {
        public const int Height = 270;
        public readonly int Width, Left, Right, Bottom;
        public int Center => Width / 2;
        public int Turn => Left + 39;
        public int Jump => Right - 39;
        public int Attack => Right - 101;
        public int ButtonY => Bottom - 36;
        public int CourseButtonX(Phase phase) => phase == Phase.Ready ? Center + 72 : Center;
        public int CourseButtonY(Phase phase) => phase == Phase.Ready ? ButtonY : phase == Phase.Paused ? 235 : 205;
        public int PauseX => Right - 23;

        public Layout(int width, int left, int right, int bottom)
        {
            Width = width;
            Left = left;
            Right = right;
            Bottom = bottom;
        }
    }

    public struct Aim
    {
        public bool Active;
        public float X, Y;
    }
}
