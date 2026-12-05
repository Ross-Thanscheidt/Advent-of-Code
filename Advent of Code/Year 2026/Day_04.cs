using System.Diagnostics;
using System.Text;

namespace Advent_of_Code
{
    public partial class Year_2026 : IYear12
    {
        public string Day_04(StringReader input)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            long totalInstructions = 0;
            long fewestInstructions = 0;

            var giantBarcode = new StringBuilder();

            bool doMoreLines = true;

            for (var line = input.ReadLine(); doMoreLines; line = input?.ReadLine())
            {
                if (line is not null)
                {
                    giantBarcode.Append(line);
                }
                else
                {
                    line = giantBarcode.ToString();
                    doMoreLines = false;
                }

                bool foundLength = false;

                for (int length = 1; !foundLength && length < line.Length; length++)
                {
                    char[] instructions = [.. line[..length]];
                    int i = 0;
                    int c = length;

                    bool lengthIsPossible = true;

                    while (!foundLength && lengthIsPossible && c < line.Length)
                    {
                        if (line[c] != '?')
                        {
                            if (instructions[i] == '?')
                            {
                                instructions[i] = line[c];
                            }
                            else if (instructions[i] != line[c])
                            {
                                lengthIsPossible = false;
                            }
                        }

                        i = ++i % length;
                        c++;

                        if (c >= line.Length && lengthIsPossible)
                        {
                            if (doMoreLines)
                            {
                                totalInstructions += length;
                            }
                            else
                            {
                                fewestInstructions += length;
                            }

                            foundLength = true;
                        }
                    }
                }

                if (!foundLength)
                {
                    if (doMoreLines)
                    {
                        totalInstructions += line.Length;
                    }
                    else
                    {
                        fewestInstructions += line.Length;
                    }
                }
            }

            stopwatch.Stop();

            return $"{totalInstructions:N0} is the total number of required instructions\r\n" +
                   $"{fewestInstructions:N0} is the fewest number of instructions required to reprint the single giant barcode\r\n" +
                   $"({stopwatch.Elapsed.TotalMilliseconds} ms)";
        }
    }
}
