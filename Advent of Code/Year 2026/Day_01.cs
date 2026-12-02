using System.Diagnostics;

namespace Advent_of_Code
{
    public partial class Year_2026 : IYear12
    {
        public string Day_01(StringReader input)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            long top3Product = 0;
            long bottom3Product = 0;

            var ids = new SortedDictionary<long, int>();

            for (var line = input.ReadLine(); line != null; line = input.ReadLine())
            {
                if (long.TryParse(line, out long key))
                {
                    if (ids.TryGetValue(key, out int count))
                    {
                        ids[key] = ++count;
                    }
                    else
                    {
                        ids.Add(key, 1);
                    }
                }
            }

            top3Product = ids.OrderByDescending(kc => kc.Value).Take(3).Aggregate(1L, (product, entry) => product * entry.Key);
            bottom3Product = ids.OrderBy(kc => kc.Value).Take(3).Aggregate(1L, (product, entry) => product * entry.Key);

            stopwatch.Stop();

            return $"{top3Product:N0} is the product of the three IDs which appear most often\r\n" +
                   $"{bottom3Product:N0} is the product of the three IDs which appear least often\r\n" +
                   $"({stopwatch.Elapsed.TotalMilliseconds} ms)";
        }
    }
}
