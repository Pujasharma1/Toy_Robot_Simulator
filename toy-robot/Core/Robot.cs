namespace toy_robot.Core
{
    public sealed class Robot
    {
        public Position? Position { get; private set; }
        public Direction? Facing { get; private set; }
        private readonly Table _table;

        public Robot(Table table) => _table = table;

        public bool IsPlaced => Position.HasValue && Facing.HasValue;

        public bool Place(int x, int y, Direction facing)
        {
            var pos = new Position(x, y);
            if (!_table.IsValid(pos))
                return false;

            Position = pos;
            Facing = facing;
            return true;
        }

        public void Move()
        {
            if (!IsPlaced) return;
            var (x, y) = Position!.Value;

            var next = Facing!.Value switch
            {
                Direction.North => new Position(x, y + 1),
                Direction.South => new Position(x, y - 1),
                Direction.East => new Position(x + 1, y),
                Direction.West => new Position(x - 1, y),
                _ => Position.Value
            };

            if (_table.IsValid(next))
                Position = next;
        }

        public void Left() { if (IsPlaced) Facing = Facing!.Value.TurnLeft(); }
        public void Right() { if (IsPlaced) Facing = Facing!.Value.TurnRight(); }

        public string Report() =>
            IsPlaced ? $"{Position!.Value},{Facing!.Value.ToString().ToUpper()}" : string.Empty;
    }
}
