using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Advent_of_Code
{
    public partial class Year_2026 : IYear12
    {
        [GeneratedRegex(@"\[(?<button>[^\]]*)\]")]
        private static partial Regex ButtonsRegex();

        private static long PressButton(long number, string button)
        {
            long result = number;

            if (button.StartsWith('*')) // [*A]
            {
                result *= int.Parse(button[1..]);
            }
            else if (button.StartsWith('/')) // [/A]
            {
                result /= int.Parse(button[1..]);
            }
            else if (button.Contains("->")) // [A->B]
            {
                string[] digits = button.Split("->");
                result = int.Parse(result.ToString().Replace(digits[0], digits[1]));
            }
            else if (button == "oct") // [oct]
            {
                result = long.Parse(Convert.ToString(result, 8));
            }
            else if (button == "bksp") // [bksp]
            {
                result /= 10;
            }
            else // [A]
            {
                result = result * 10 + long.Parse(button);
            }

            return result < 10_000 ? result : number;
        }

        public string Day_05(StringReader input)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            long limitedSum = 0;
            long unlimitedSum = 0;

            var numbers = new Dictionary<long, (int ButtonCount, List<int> ButtonsToExplore)>();

            for (var line = input.ReadLine(); line != null; line = input.ReadLine())
            {
                List<string> buttons = [.. ButtonsRegex().Matches(line).Select(m => m.Value[1..^1])];

                numbers.Clear();
                numbers.Add(0, (0, [.. Enumerable.Range(0, buttons.Count)]));

                while (numbers.Any(kv => kv.Value.ButtonsToExplore.Count > 0))
                {
                    (long Number, (int ButtonCount, List<int> ButtonsToExplore)) = numbers.First(kv => kv.Value.ButtonsToExplore.Count > 0);

                    foreach (int buttonIndex in ButtonsToExplore)
                    {
                        long result = PressButton(Number, buttons[buttonIndex]);

                        if (result != Number && !numbers.ContainsKey(result))
                        {
                            numbers.Add(result, (ButtonCount + 1, [.. Enumerable.Range(0, buttons.Count)]));
                        }
                    }

                    numbers[Number].ButtonsToExplore.Clear();
                }

                limitedSum += numbers.Where(kv => kv.Value.ButtonCount <= 3).Sum(kv => kv.Key);
                unlimitedSum += numbers.Sum(kv => kv.Key);
            }

            stopwatch.Stop();

            return $"{limitedSum:N0} is the sum of every number reachable in at most three button presses\r\n" +
                   $"{unlimitedSum:N0} is the sum of every number reachable in any number of button presses\r\n" +
                   $"({stopwatch.Elapsed.TotalMilliseconds} ms)";
        }
    }
}
