using System.Text.RegularExpressions;

namespace toy_robot.Core
{
    public interface ICommand
    {
        void Execute(Robot robot, Action<string> writeOutput);
    }
    public sealed record PlaceCommand(int X, int Y, Direction Facing) : ICommand
    {
        public void Execute(Robot robot, Action<string> writeOutput) => robot.Place(X, Y, Facing);
    }
    public sealed class MoveCommand : ICommand { public void Execute(Robot r, Action<string> w) => r.Move(); }
    public sealed class LeftCommand : ICommand { public void Execute(Robot r, Action<string> w) => r.Left(); }
    public sealed class RightCommand : ICommand { public void Execute(Robot r, Action<string> w) => r.Right(); }
    public sealed class ReportCommand : ICommand
    {
        public void Execute(Robot r, Action<string> writeOutput)
        {
            var s = r.Report();
            if (!string.IsNullOrEmpty(s)) writeOutput(s);
        }
    }

    public static class CommandParser
    {
        private static readonly Regex PlaceRegex = new(
            @"^PLACE\s+(?<x>\d+)\s*,\s*(?<y>\d+)\s*,\s*(?<f>NORTH|SOUTH|EAST|WEST)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static IEnumerable<ICommand> ParseLines(IEnumerable<string> lines)
        {
            foreach (var line in lines.Select(l => l.Trim()).Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                var upper = line.ToUpperInvariant();
                if (upper == "MOVE") yield return new MoveCommand();
                else if (upper == "LEFT") yield return new LeftCommand();
                else if (upper == "RIGHT") yield return new RightCommand();
                else if (upper == "REPORT") yield return new ReportCommand();
                else
                {
                    var m = PlaceRegex.Match(line);
                    if (m.Success)
                    {
                        yield return new PlaceCommand(
                            int.Parse(m.Groups["x"].Value),
                            int.Parse(m.Groups["y"].Value),
                            Enum.Parse<Direction>(m.Groups["f"].Value, true)
                        );
                    }
                }
            }
        }
    }
}
