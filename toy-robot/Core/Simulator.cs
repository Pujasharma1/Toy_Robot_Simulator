namespace toy_robot.Core
{
    public sealed class Simulator
    {
        private readonly Robot _robot;

        public Simulator(Robot robot) => _robot = robot;

        public void Run(IEnumerable<ICommand> commands, Action<string> writeOutput)
        {
            var placed = _robot.IsPlaced;
            foreach (var cmd in commands)
            {
                if (!placed && cmd is not PlaceCommand) continue;
                cmd.Execute(_robot, writeOutput);
                placed = _robot.IsPlaced || placed;
            }
        }
    }
}
