using System.Diagnostics;
using Advent_of_Code.Year_2026_Day_03;

namespace Advent_of_Code
{
    public partial class Year_2026 : IYear12
    {
        public string Day_03(StringReader input)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            long squares = 0;
            long rotatedSquares = 0;

            var trees = new List<Position>();

            int row = 0;

            for (var line = input.ReadLine(); line != null; line = input.ReadLine())
            {
                foreach ((int column, char content) in line.Index())
                {
                    if (content == '#')
                    {
                        trees.Add(new Position(column, row));
                    }
                }

                row++;
            }

            foreach (Position tree in trees)
            {
                squares += trees.Count(t =>
                    t.X == tree.X &&
                    t.Y > tree.Y &&
                    trees.Contains(new Position(tree.X + (t.Y - tree.Y), tree.Y)) &&
                    trees.Contains(new Position(tree.X + (t.Y - tree.Y), t.Y)));

                rotatedSquares += trees.Count(t =>
                    t != tree &&
                    t.X >= tree.X && t.Y > tree.Y &&
                    trees.Contains(new Position(t.X - tree.Distance(t).dy, t.Y + tree.Distance(t).dx)) &&
                    trees.Contains(new Position(tree.X - tree.Distance(t).dy, tree.Y + tree.Distance(t).dx))
                    );
            }

            stopwatch.Stop();

            return $"{squares:N0} is how many squares the map contains\r\n" +
                   $"{rotatedSquares:N0} is how many squares the map contains (allowing for rotated squares)\r\n" +
                   $"({stopwatch.Elapsed.TotalMilliseconds} ms)";
        }
    }
}
