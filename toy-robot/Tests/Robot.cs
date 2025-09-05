using toy_robot.Core;
using Xunit;

namespace toy_robot.Tests
{
    public class RobotTests
    {
        [Fact]
        public void Place_ShouldSetPosition()
        {
            var robot = new Robot(new Table());
            Assert.IsTrue(robot.Place(0, 0, Direction.North));
            Assert.AreEqual("0,0,NORTH", robot.Report());
        }

        [Fact]
        public void Move_ShouldAdvanceNorth()
        {
            var robot = new Robot(new Table());
            robot.Place(0, 0, Direction.North);
            robot.Move();
            Assert.AreEqual("0,1,NORTH", robot.Report());
        }

        [Fact]
        public void Move_ShouldNotFall()
        {
            var robot = new Robot(new Table());
            robot.Place(0, 4, Direction.North);
            robot.Move();
            Assert.AreEqual("0,4,NORTH", robot.Report()); // ignored
        }

        [Fact]
        public void Left_ShouldRotate()
        {
            var robot = new Robot(new Table());
            robot.Place(0, 0, Direction.North);
            robot.Left();
            Assert.AreEqual("0,0,WEST", robot.Report());
        }

        [Fact]
        public void Simulator_ShouldHandleSequence()
        {
            var robot = new Robot(new Table());
            var sim = new Simulator(robot);
            var input = new[]
            {
            "PLACE 1,2,EAST", "MOVE", "MOVE", "LEFT", "MOVE", "REPORT"
        };
            var commands = CommandParser.ParseLines(input);

            var outputs = new List<string>();
            sim.Run(commands, outputs.Add);

            Assert.ContainsSingle(outputs);
            Assert.AreEqual("3,3,NORTH", outputs[0]);
        }
    }
}
 