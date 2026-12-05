internal class Program
{
    private static void Main(string[] args)
    {
        var lines = File.ReadAllLines("input.aoc");
        long result = 0;
        foreach (var line in lines)
        {
            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < line.Length; i++)
            {
                int val = line[i] - '0';
                if (stack.Count == 0)
                {
                    stack.Push(val);
                    continue;
                }

                int needToKeep = Math.Max(0, 12 - (line.Length - i));
                while (stack.Count > needToKeep && stack.Peek() < val)
                {
                    stack.Pop();
                }

                stack.Push(val);
            }

            if (stack.Count < 12)
            {
                throw new Exception();
            }

            string num = string.Join("", stack.Select(s => s.ToString()).Reverse().Take(12));
            result += long.Parse(num);
        }

        Console.WriteLine(result);
    }

    private static void P1(string[] args)
    {
        var lines = File.ReadAllLines("input.aoc");
        int result = 0;
        foreach (var line in lines)
        {
            int largestIndex = -1;
            int largestVal = -1;
            for (int i = line.Length - 2; i >= 0; i--)
            {
                int val = line[i] - '0';
                if (val >= largestVal)
                {
                    largestIndex = i;
                    largestVal = val;
                }
            }

            int max = line[(largestIndex + 1)..].Max(c => c - '0');

            result += largestVal * 10 + max;
        }

        Console.WriteLine(result);
    }
}