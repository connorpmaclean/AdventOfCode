public class Program
{
	public static void Main(string[] args)
	{
		P1();
		P2();
	}

	public static void P1()
	{
		var input = File.ReadAllLines("./input.aoc");

		var top3 = input
			.GroupBy(i => i)
			.OrderByDescending(g => g.Count())
			.Take(3)
			.Select(g => long.Parse(g.Key))
			.Aggregate((x, y) => x * y);

		Console.WriteLine(top3);
	}

	public static void P2()
	{
		var input = File.ReadAllLines("./input.aoc");
		var bot3 = input
			.GroupBy(i => i)
			.OrderBy(g => g.Count())
			.Take(3)
			.Select(g => long.Parse(g.Key))
			.Aggregate((x, y) => x * y);

		Console.WriteLine(bot3);
	}
}