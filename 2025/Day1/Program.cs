internal class Program
{
    public static async Task Main(string[] args)
    {
        await P2();
    }

    private static async Task P2()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");

        int pos = 50;
        int count = 0;
        foreach (var line in lines)
        {
            char dir = line[0];
            int val = int.Parse(new string(line.Skip(1).ToArray()));
            int prevPos = pos;

            if (dir == 'L')
            {
                pos -= val;
            }
            else
            {
                pos += val;
            }

            int abs = Math.Abs(pos);
            count += abs / 100;

            if (pos <= 0 && prevPos != 0)
            {
                count++;
            }

            pos %= 100;
            if (pos < 0)
            {
                pos += 100;
            }

            Console.Write(line + " ");
            Console.Write(pos + " ");
            Console.WriteLine(count);

            //if (pos == 0)
            //{
            //    count++;
            //}
        }

        Console.WriteLine(count);
    }

    private static async Task P1()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");

        int pos = 50;
        int count = 0;
        foreach (var line in lines)
        {
            char dir = line[0];
            int val = int.Parse(new string(line.Skip(1).ToArray()));

            if (dir == 'L')
            {
                pos -= val;
            }
            else
            {
                pos += val;
            }

            pos %= 100;

            if (pos == 0)
            {
                count++;
            }
        }

        Console.WriteLine(count);
    }
}