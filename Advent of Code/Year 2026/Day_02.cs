using System.Diagnostics;
namespace Advent_of_Code
{
    public partial class Year_2026 : IYear12
    {
        const string Waypoints = "roygbvroygbv";

        public string Day_02(StringReader input)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            long travelDistance = 0;
            long maxTravelDistance = 0;

            var instructions = new Dictionary<char, int>();

            int waypoint = 0;

            for (var line = input.ReadLine(); line != null; line = input.ReadLine())
            {
                foreach (char next in line)
                {
                    if (Waypoints.Contains(next))
                    {
                        if (instructions.TryGetValue(next, out int count))
                        {
                            instructions[next] = ++count;
                        }
                        else
                        {
                            instructions.Add(next, 1);
                        }

                        travelDistance += Waypoints[(waypoint + 1)..].IndexOf(next) + 1;
                        waypoint = Waypoints.IndexOf(next);
                    }
                }
            }

            waypoint = 0;

            while (instructions.Count > 0)
            {
                (char next, int distance) = instructions.Select(entry => (entry.Key, Waypoints[(waypoint + 1)..].IndexOf(entry.Key) + 1)).OrderByDescending(e => e.Item2).First();

                if (next == Waypoints[waypoint])
                {
                    maxTravelDistance += distance * instructions[next];
                    instructions.Remove(next);
                }
                else
                {
                    maxTravelDistance += distance;

                    if (instructions[next] == 1)
                    {
                        instructions.Remove(next);
                    }
                    else
                    {
                        instructions[next]--;
                    }
                }

                waypoint = Waypoints.IndexOf(next);
            }

            stopwatch.Stop();

            return $"{travelDistance:N0} is the distance the program would cause the robot to travel\r\n" +
                   $"{maxTravelDistance:N0} is the distance the rearranged program would cause the robot to travel\r\n" +
                   $"({stopwatch.Elapsed.TotalMilliseconds} ms)";
        }
    }
}
