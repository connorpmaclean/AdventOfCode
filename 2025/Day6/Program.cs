

namespace AOC
{
    using AocHelper;
    using System.Linq;

    internal class Program
    {
        // 302193241 too low
        // 5873191732773 correct
        private static void Main(string[] args)
        {
            P2();

        }

        // 162515152259234 too high
        private static void P2()
        {
            var lines = File.ReadAllLines("input.aoc");
            int maxSize = 4;

            var comps = lines[lines.Length - 1].Split(" ", StringSplitOptions.RemoveEmptyEntries);

            var ops = comps.Select<string, Func<long, long, long>>(x => x switch
            {
                "*" => (long acc, long val) => acc * val,
                "+" => (long acc, long val) => acc + val,
                _ => throw new Exception()
            }).ToList();

            
            List<int?[]> parsedLines = new List<int?[]>();
            for (int y = 0; y < lines.Length - 1; y++)
            {
                int insertIndex = 0;
                int?[] vals = new int?[ops.Count * maxSize];
                var line = lines[y];
                for (int x = 0; x < line.Length; x++)
                {
                    if ((x + 1) % (maxSize + 1) == 0)
                    {
                        continue;
                    }

                    char c = line[x];
                    if (c == ' ')
                    {
                        vals[insertIndex++] = null;
                    }
                    else
                    {
                        vals[insertIndex++] = c - '0';
                    }
                }

                parsedLines.Add(vals);
            }

            var nums = new List<long>();
            for (int x = 0; x < ops.Count * maxSize; x++)
            {
                long final = 0;
                foreach (var line in parsedLines)
                {
                    int? val = line[x];
                    if (val == null)
                    {
                        continue;
                    }

                    final *= 10;
                    final += val.Value;
                }

                nums.Add(final);
            }

            int numIndex = 0;
            long total = 0;
            foreach (var op in ops)
            {
                long result = 0;
                for (int i = 0; i < maxSize; i++)
                {
                    if (i == 0)
                    {
                        result = nums[numIndex++];
                    }
                    else
                    {
                        result = op(nums[numIndex++], result);
                    }
                }

                total += result;
            }

            Console.WriteLine(total);
        }

        private static void P1()
        {
            var lines = File.ReadAllLines("input.aoc");

            var comps = lines[lines.Length - 1].Split(" ", StringSplitOptions.RemoveEmptyEntries);

            var ops = comps.Select<string, Func<long, long, long>>(x => x switch
            {
                "*" => (long acc, long val) => acc * val,
                "+" => (long acc, long val) => acc + val,
                _ => throw new Exception()
            }).ToList();

            long[] accs = new long[ops.Count];
            for (int y = 0; y < lines.Length - 1; y++)
            {
                lines[y].ParseMany<long>("", " ", out long[] values);

                if (y == 0)
                {
                    for (int x = 0; x < values.Length; x++)
                    {
                        accs[x] = values[x];
                    }
                }
                else
                {
                    for (int x = 0; x < values.Length; x++)
                    {
                        checked
                        {
                            accs[x] = ops[x](values[x], accs[x]);
                        }
                    }
                }
            }

            checked
            {
                var result = accs.Sum();
                Console.WriteLine(result);
            }
        }
    }
}