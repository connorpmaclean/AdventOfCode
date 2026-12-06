using System.Text.RegularExpressions;

internal class Program
{
    private static string sample = File.ReadAllLines("./sample.aoc")[0];
    private static string input = File.ReadAllLines("./input.aoc")[0];

    private static void Main(string[] args)
    {
        var parsed = ParseInput(input);
        Console.WriteLine(string.Join(", ", parsed));
        var lambdas = ParseLambdas(parsed);

        var store = new HashSet<int>();
        TraverseP2(0, lambdas, 0, store);
        Console.WriteLine(store.Count);
        Console.WriteLine(store.Sum());
    }

    public static void TraverseP2(int depth, Func<int, int>[] lambdas, int curr, HashSet<int> store)
    {
        for (int i = 0; i < lambdas.Length; i++)
        {
            int next = lambdas[i](curr);
            if (next > 9999)
            {
                continue;
            }

            if(!store.Add(next))
            {
                continue;
            }

            TraverseP2(depth + 1, lambdas, next, store);
        }
    }

    public static void TraverseP1(int depth, Func<int, int>[] lambdas, int curr, HashSet<int> store)
    {
        if (depth >= 3)
        {
            return;
        }

        foreach (var lambda in lambdas)
        {
            int next = lambda(curr);
            store.Add(next);
            TraverseP1(depth + 1, lambdas, next, store);
        }
    }

    public static string[] ParseInput(string input)
    {
        return Regex.Matches(input, @"\[([^\[\]]*)\]")
            .Cast<Match>()
            .Select(match => match.Groups[1].Value)
            .ToArray();
    }

    public static Func<int, int>[] ParseLambdas(string[] parsed)
    {
        var lambdas = new List<Func<int, int>>();

        foreach (var item in parsed)
        {
            Func<int, int> lambda = item switch
            {
                "oct" => (x) => int.Parse(Convert.ToString(x, 8)),
                "bksp" => (x) =>
                {
                    string asStr = x.ToString();
                    if (asStr.Length <= 1)
                    {
                        return 0;
                    }
                    else
                    {
                        return int.Parse(asStr[0 .. ^1]);
                    }
                },
                ['*', var s] => (x) =>
                {
                    int m = s - '0';
                    return  x * m;
                },
                ['/', var s] => (x) =>
                {
                    int d = s - '0';
                    return  x / d;
                },
                [var s, '-', '>', var t] => (x) =>
                {
                    return int.Parse(x.ToString().Replace(s, t));
                },
                var s => (x) => x * 10 + int.Parse(s)
                
            };

            lambdas.Add(lambda);
        }

        return lambdas.ToArray();
    }
}