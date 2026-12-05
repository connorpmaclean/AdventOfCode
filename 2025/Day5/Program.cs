using AocHelper;
using System.Runtime.CompilerServices;

internal class Program
{
    private record Range()
    {
        public long Start { get; set; }
        public long End { get; set; }

        public bool In(long input)
        {
            return input >= Start && input <= End;
        }
    }

    // 568 too low
    // 601 too low, someone else
    // 623 correct
    private static void Main(string[] args)
    {
        P2();
    }

    private static void P1()
    {
        var lines = File.ReadAllLines("./input.aoc");
        var ranges = new List<Range>();
        var ids = new List<long>();

        int i = 0;
        for (; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrEmpty(line))
            {
                i++;
                break;
            }

            line.Parse<long>(out long start, "-").Parse(out long end);
            ranges.Add(new Range() { Start = start, End = end });
        }

        for (; i < lines.Length; i++)
        {
            string line = lines[i];
            line.Parse(out long val);
            ids.Add(val);
        }

        int count = 0;
        foreach (long id in ids)
        {
            foreach (Range range in ranges)
            {
                if (range.In(id))
                {
                    count++;
                    break;
                }
            }
        }

        Console.WriteLine(count);
    }

    // 342291610519606 too low
    private static void P2()
    {
        var lines = File.ReadAllLines("./input.aoc");
        var ranges = new List<Range>();
        var ids = new List<long>();

        int i = 0;
        for (; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrEmpty(line))
            {
                i++;
                break;
            }

            line.Parse<long>(out long start, "-").Parse(out long end);
            ranges.Add(new Range() { Start = start, End = end });
        }

        var sorted = ranges.OrderBy(r => r.Start).ThenBy(r => r.End).ToList();
        for (int j = 1; j < sorted.Count; j++)
        {
            var prev = sorted[j - 1];
            var curr = sorted[j];

            if (curr.Start <= prev.End)
            {
                prev.End = Math.Max(prev.End, curr.End);
                sorted.RemoveAt(j);
                j--;
            }
        }

        long valid = 0;
        foreach (var range in sorted)
        {
            valid += range.End - range.Start + 1;
        }

        Console.WriteLine(valid);
    }

    private static void P1Smarter()
    {
        Console.WriteLine("Hello, World!");

        var lines = File.ReadAllLines("./input.aoc");
        var ranges = new List<Range>();
        var ids = new List<long>();

        int i = 0;
        for (; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrEmpty(line))
            {
                i++;
                break;
            }

            line.Parse<long>(out long start, "-").Parse(out long end);
            ranges.Add(new Range() { Start = start, End = end });
        }

        for (; i < lines.Length; i++)
        {
            string line = lines[i];
            line.Parse(out long val);
            ids.Add(val);
        }

        var sorted = ranges.OrderBy(r => r.Start).ThenBy(r => r.End).ToList();
        for (int j = 1; j < sorted.Count; j++)
        {
            var prev = sorted[j - 1];
            var curr = sorted[j];

            if (curr.Start <= prev.End)
            {
                prev.End = Math.Max(prev.End, curr.End);
                sorted.RemoveAt(j);
                j--;
            }
        }

        int count = 0;
        foreach (var id in ids)
        {
            Range rangeToCheck = sorted[0];
            for (int j = 1; j < sorted.Count; j++)
            {
                if (sorted[j].Start > id)
                {
                    break;
                }

                rangeToCheck = sorted[j];
            }

            if (id >= rangeToCheck.Start && id <= rangeToCheck.End)
            {
                count++;
            }
        }

        Console.WriteLine(count);
    }
}