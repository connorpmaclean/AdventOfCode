using AocHelper;

internal class Program
{
    private static void Main(string[] args)
    {
        Part2();
    }

    public static void Part2()
    {
        int total = 0;

        var input = string.Join("", File.ReadAllLines("./input.aoc"));
        int cost = HandleRow(input);
        Console.WriteLine($"{input} {cost}");
        total += cost;

        Console.WriteLine(total);
    }

    public static void Part1()
    {
        int total = 0;
        foreach (string line in File.ReadAllLines("./input.aoc"))
        {
            int cost = HandleRow(line);
            Console.WriteLine($"{line} {cost}");
            total += cost;
        }

        Console.WriteLine(total);
    }

    public static int HandleRow(string row)
    {
        var chars = row.Trim('?').ToCharArray();
        if (chars.Length == 0)
        {
            return 1;
        }

        for (int i = 1; i < chars.Length; i++)
        {
            bool possible = true;
            for (int j = 0; j < i; j++)
            {
                char target = '?';

                
                for (int k = j; k < chars.Length; k += i)
                {
                    char curr = chars[k];
                    if (target == '?')
                    {
                        target = curr;
                        continue;
                    }

                    if (target != curr && curr != '?')
                    {
                        possible = false;
                        break;
                    }
                }

                if (!possible)
                {
                    break;
                }
            }

            if (possible)
            {
                return i;
            }
        }

        return chars.Length;
    }
}