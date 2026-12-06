internal class Program
{
    private static void Main(string[] args)
    {
        P2();
    }

    public static void P2()
    {
        string roygbv = "roygbv";
        var order = "oygbvr".Select((c, i) => (c, i)).ToDictionary<char, int>();

        var lookup = roygbv.Select((c, i) => (c, i)).ToDictionary<char, int>();

        int dist = 0;
        string path = File.ReadAllLines("./input.aoc")[0];
        var steps = path.OrderByDescending(c => order[c]);

        Console.WriteLine(string.Join("", steps));

        int currentIndex = 0;
        foreach (char next in steps)
        {
            var nextIndex = lookup[next];
            dist += nextIndex - currentIndex;

            if (nextIndex <= currentIndex)
            {
                dist += roygbv.Length;
            }

            currentIndex = nextIndex;
        }

        Console.WriteLine(dist);
    }

    public static void P1()
    {
        string roygbv = "roygbv";

        var lookup = roygbv.Select((c, i) => (c, i)).ToDictionary<char, int>();

        int dist = 0;
        string path = File.ReadAllLines("./input.aoc")[0];

        int currentIndex = 0;
        foreach (char next in path)
        {
            var nextIndex = lookup[next];
            dist += nextIndex - currentIndex;

            if (nextIndex <= currentIndex)
            {
                dist += roygbv.Length;
            }

            currentIndex = nextIndex;
        }

        Console.WriteLine(dist);
    }
}