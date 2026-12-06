using System.Data;
using System.Reflection.Metadata;
using AocHelper;

internal class Program
{

    // 50 failed
    private static void Main(string[] args)
    {
        var map = File.ReadAllLines("./sampleRot2.aoc").GetMap<char>(out int xLength, out int yLength);

        int total = 0;
        for (int i = 0; i < xLength / 2 + 1; i++)
        {
            map.PrintMap(xLength, yLength);
            total += P1(map, xLength, yLength);
            RotateCW(map, xLength, yLength);
        }

        Console.WriteLine(total);
    }

    public static void RotateCW(char[,] map, int xLength, int yLength)
    {
        int xStart = 0;
        int xEnd = xLength - 1;
        int yStart = 0;
        int yEnd = yLength - 1;

        while (xStart < xEnd)
        {
            char c = map[xStart, yStart];
            for (int i = xStart + 1; i <= xEnd; i++)
            {
                var next = map[i, yStart];
                map[i, yStart] = c;
                c = next;
            }

            for (int i = yStart + 1; i <= yEnd; i++)
            {
                var next = map[xEnd, i];
                map[xEnd, i] = c;
                c = next;
            }

            for (int i = xEnd - 1; i >= xStart; i--)
            {
                var next = map[i, yEnd];
                map[i, yEnd] = c;
                c = next;
            }

            for (int i = yEnd - 1; i >= yStart; i--)
            {
                var next = map[xStart, i];
                map[xStart, i] = c;
                c = next;
            }

            xStart++;
            yStart++;
            xEnd--;
            yEnd--;

        }
    }

    public static int P1(char[,] map, int xLength, int yLength)
    {
        //var map = File.ReadAllLines("./input.aoc").GetMap<char>(out int xLength, out int yLength);

        var treesByRow = new Dictionary<int, SortedSet<int>>();
        var treesByCol = new Dictionary<int, SortedSet<int>>();

        for (int y = 0; y < yLength; y++)
        {
            for (int x = 0; x < xLength; x++)
            {
                if (map[x,y] == '#')
                {
                    var row = treesByRow.GetOrAdd(y, () => new SortedSet<int>());
                    row.Add(x);

                    var col = treesByCol.GetOrAdd(x, () => new SortedSet<int>());
                    col.Add(y);
                }
            }
        }

        int count = 0;
        for (int y = 0; y < yLength; y++)
        {
            bool hasAny = treesByRow.TryGetValue(y, out var row);
            if (!hasAny || row == null || row.Count < 2)
            {
                continue;
            }

            var rowList = row.ToList();
            for (int i = 0; i < rowList.Count; i++)
            {
                for (int j = i + 1; j < rowList.Count; j++)
                {
                    int x1 = rowList[i];
                    int x2 = rowList[j];
                    hasAny = treesByCol.TryGetValue(x1, out var col1);
                    if (!hasAny || col1 == null)
                    {
                        continue;
                    }

                    hasAny = treesByCol.TryGetValue(x2, out var col2);
                    if (!hasAny || col2 == null)
                    {
                        continue;
                    }

                    int dist = x2 - x1;
                    int yToCheck = y + dist;
                    if (yToCheck >= yLength)
                    {
                        break;
                    }

                    if (col1.Contains(yToCheck) && col2.Contains(yToCheck))
                    {
                        count++;

                        //Console.WriteLine($"{x1}, {y} - {x2}, {yToCheck}");
                    }
                }
            }
        }

        Console.WriteLine(count);
        return count;
    }
}