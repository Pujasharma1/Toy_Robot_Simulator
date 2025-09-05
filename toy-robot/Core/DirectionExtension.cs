namespace toy_robot.Core
{
    public enum Direction
    {

        North = 0,
        East = 1,
        South = 2,
        West = 3,
    }
    public static class DirectionExtension
    {
        public static Direction TurnLeft(this Direction dir) =>
        dir switch
        {
            Direction.North => Direction.East,
            Direction.East => Direction.South,
            Direction.South => Direction.West,
            Direction.West => Direction.North,
            _ =>dir
            };

        
    public static Direction TurnRight(this Direction dir) =>
        dir switch
        {
            Direction.North => Direction.East,
            Direction.East => Direction.South,
            Direction.South => Direction.West,
            Direction.West => Direction.North,
            _ => dir
        };

}
    }

