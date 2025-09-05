namespace toy_robot.Core
{
    public sealed class Table
    {
        public int Width { get; }
        public int Height { get; }

        public Table(int width = 5, int height = 5)
        {
            Width = width;
            Height = height;
        }

        public bool IsValid(Position p) => p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;
    }
}
