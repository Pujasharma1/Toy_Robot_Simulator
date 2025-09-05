using toy_robot.Core;

static IEnumerable<string> ReadInput(string[] args)
{
    if (args.Length == 2 && args[0] == "--file" && File.Exists(args[1]))
        return File.ReadLines(args[1]);
    return Console.In.ReadToEnd().Split(Environment.NewLine);
}

var table = new Table(5, 5);
var robot = new Robot(table);
var sim = new Simulator(robot);

var lines = ReadInput(args);
var commands = CommandParser.ParseLines(lines);

sim.Run(commands, s => Console.WriteLine(s));

Console.WriteLine("Hello, World!");
